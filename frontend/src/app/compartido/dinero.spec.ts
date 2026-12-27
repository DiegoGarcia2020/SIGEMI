import { registerLocaleData } from '@angular/common';
import localeEsEc from '@angular/common/locales/es-EC';
import { aCentavos, formatearDinero, leerCentavos } from './dinero';

describe('dinero', () => {
  beforeAll(() => registerLocaleData(localeEsEc));

  it('muestra dólares con coma decimal y punto de miles (RNF-06)', () => {
    expect(formatearDinero(125050)).toBe('$1.250,50');
    expect(formatearDinero(5)).toBe('$0,05');
  });

  it.each([
    ['5', 500],
    ['5,00', 500],
    ['5.5', 550],
    [' 0,10 ', 10],
    ['1.250,50', 125050],
  ])('lee «%s»', (texto, centavos) => {
    expect(leerCentavos(texto)).toBe(centavos);
  });

  it.each(['', 'abc', '-5', '5,123', '5,', '1,2,3'])('rechaza «%s»', (texto) => {
    expect(leerCentavos(texto)).toBeNull();
  });

  it('convierte sin errores de redondeo', () => {
    expect(aCentavos(1.15)).toBe(115);
    expect(aCentavos(0.1) + aCentavos(0.2)).toBe(30);
  });
});
