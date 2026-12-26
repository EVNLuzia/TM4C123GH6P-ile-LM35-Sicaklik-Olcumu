#include <stdint.h>
#include <stdbool.h>
#include <stdio.h>
#include "driverlib/adc.h"
#include "inc/hw_memmap.h"
#include "driverlib/gpio.h"
#include "driverlib/sysctl.h"
#include "driverlib/uart.h"
#ifndef PART_TM4C123GH6PM
#define PART_TM4C123GH6PM
#endif
#include "driverlib/pin_map.h"

#define LCD_PORT GPIO_PORTB_BASE
#define RS   GPIO_PIN_0
#define E    GPIO_PIN_1
#define DATA (GPIO_PIN_4 | GPIO_PIN_5 | GPIO_PIN_6 | GPIO_PIN_7)
#define HZ   16000000u

static void bekle_us(uint32_t us)
{
    SysCtlDelay((16u * us + 2u) / 3u);
}

static void lcd_nibble(uint8_t veri)
{
    GPIOPinWrite(LCD_PORT, DATA, (veri & 15u) << 4);
    bekle_us(1);
    GPIOPinWrite(LCD_PORT, E, E);
    bekle_us(1);
    GPIOPinWrite(LCD_PORT, E, 0);
    bekle_us(1);
}

static void lcd_yaz(bool harf, uint8_t veri)
{
    GPIOPinWrite(LCD_PORT, RS, harf ? RS : 0);
    lcd_nibble(veri >> 4);
    lcd_nibble(veri);
    bekle_us(60);
}

static void lcd_baslat(void)
{
    GPIOPinTypeGPIOOutput(LCD_PORT, DATA | RS | E);
    GPIOPinWrite(LCD_PORT, DATA | RS | E, 0);
    bekle_us(50000);
    lcd_nibble(3); bekle_us(5000);
    lcd_nibble(3); bekle_us(200);
    lcd_nibble(3); bekle_us(200);
    lcd_nibble(2); bekle_us(200);
    lcd_yaz(false, 0x28);  /* 4 bit, 2 satir */
    lcd_yaz(false, 0x08);
    lcd_yaz(false, 0x01);
    bekle_us(2500);
    lcd_yaz(false, 0x06);
    lcd_yaz(false, 0x0C);
}

static void adc_baslat(void)
{
    SysCtlPeripheralEnable(SYSCTL_PERIPH_GPIOE);
    while (!SysCtlPeripheralReady(SYSCTL_PERIPH_GPIOE)) {}
    GPIOPinTypeADC(GPIO_PORTE_BASE, GPIO_PIN_3); /* LM35DZ VOUT: PE3/AIN0 */
    SysCtlPeripheralEnable(SYSCTL_PERIPH_ADC0);
    while (!SysCtlPeripheralReady(SYSCTL_PERIPH_ADC0)) {}
    ADCSequenceDisable(ADC0_BASE, 3);
    ADCSequenceConfigure(ADC0_BASE, 3, ADC_TRIGGER_PROCESSOR, 0);
    ADCSequenceStepConfigure(ADC0_BASE, 3, 0, ADC_CTL_CH0 | ADC_CTL_IE | ADC_CTL_END);
    ADCHardwareOversampleConfigure(ADC0_BASE, 16);
    ADCSequenceEnable(ADC0_BASE, 3);
}

static uint32_t adc_oku(void)
{
    uint32_t sonuc;
    ADCIntClear(ADC0_BASE, 3);
    ADCProcessorTrigger(ADC0_BASE, 3);
    while (!ADCIntStatus(ADC0_BASE, 3, false)) {}
    ADCSequenceDataGet(ADC0_BASE, 3, &sonuc);
    return sonuc;
}

static void lcd_satir(uint8_t adres, const char *metin)
{
    unsigned int i;
    lcd_yaz(false, adres);
    for (i = 0; i < 16; ++i)
        lcd_yaz(true, *metin ? *metin++ : ' ');
}

int main(void)
{
    uint32_t adc;
    unsigned int onda;
    char adc_satiri[17], sicaklik[17];
    const char *p;
    SysCtlClockSet(SYSCTL_SYSDIV_1 | SYSCTL_USE_OSC |
                   SYSCTL_OSC_MAIN | SYSCTL_XTAL_16MHZ);
    SysCtlPeripheralEnable(SYSCTL_PERIPH_GPIOA);
    SysCtlPeripheralEnable(SYSCTL_PERIPH_GPIOB);
    SysCtlPeripheralEnable(SYSCTL_PERIPH_UART0);
    while (!SysCtlPeripheralReady(SYSCTL_PERIPH_GPIOA)) {}
    while (!SysCtlPeripheralReady(SYSCTL_PERIPH_GPIOB)) {}
    while (!SysCtlPeripheralReady(SYSCTL_PERIPH_UART0)) {}

    lcd_baslat();

    GPIOPinConfigure(GPIO_PA0_U0RX);
    GPIOPinConfigure(GPIO_PA1_U0TX);
    GPIOPinTypeUART(GPIO_PORTA_BASE, GPIO_PIN_0 | GPIO_PIN_1);
    UARTConfigSetExpClk(UART0_BASE, HZ, 9600,
        UART_CONFIG_WLEN_8 | UART_CONFIG_STOP_ONE | UART_CONFIG_PAR_NONE);
    UARTFIFOEnable(UART0_BASE);

    adc_baslat();
    for (;;) {
        adc = adc_oku();
        /* 3.3 V referans ve 10 mV/C ile mV degeri, 0.1 C degerine esittir. */
        onda = (unsigned int)((3300u * adc + 2048u) / 4096u);
        snprintf(adc_satiri, sizeof(adc_satiri), "ADC=%u", (unsigned int)adc);
        snprintf(sicaklik, sizeof(sicaklik), "LM35: %u.%u C", onda / 10u, onda % 10u);
        lcd_satir(0x80, adc_satiri);
        lcd_satir(0xC0, sicaklik);
        for (p = adc_satiri; *p; ++p)
            UARTCharPut(UART0_BASE, *p);
        UARTCharPut(UART0_BASE, '\r');
        UARTCharPut(UART0_BASE, '\n');
        SysCtlDelay(HZ / 3u);
    }
}
