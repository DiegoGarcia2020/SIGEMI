import { registerLocaleData } from '@angular/common';
import localeEsEc from '@angular/common/locales/es-EC';
import { avisoCajaPendiente } from './caja-pendiente';
import { CajaDTO } from './caja.dto';

const CAJA: CajaDTO = {
  idCaja: 1,
  fechaApertura: '2026-12-25T07:30:00',
  montoInicial: 20,
  estadoCaja: 'ABIERTA',
  efectivoAcumulado: 20,
};

describe('avisoCajaPendiente (RF-22)', () => {
  beforeAll(() => registerLocaleData(localeEsEc));

  it('avisa si la caja es de un día anterior', () => {
    expect(avisoCajaPendiente(CAJA, new Date('2026-12-26T08:00:00'))).toBe(
      'Falta cerrar la caja del 25/12/2026; avise al Administrador',
    );
  });

  it('no avisa si la caja es de hoy o no hay caja', () => {
    expect(avisoCajaPendiente(CAJA, new Date('2026-12-25T23:59:00'))).toBe('');
    expect(avisoCajaPendiente(null)).toBe('');
  });
});
