import { TestBed } from '@angular/core/testing';
import { ApplicationRef } from '@angular/core';
import { ConfirmacionService } from './confirmacion.service';

describe('Cuadro del motivo (RF-11, RF-21)', () => {
  const cuadro = () => document.querySelector<HTMLElement>('mat-dialog-container')!;
  const enviar = async (motivo: string) => {
    const campo = cuadro().querySelector('input')!;
    campo.value = motivo;
    campo.dispatchEvent(new Event('input'));
    const evento = new Event('submit', { cancelable: true });
    cuadro().querySelector('form')!.dispatchEvent(evento);
    expect(evento.defaultPrevented).toBe(true);
    await TestBed.inject(ApplicationRef).whenStable();
  };

  it('exige escribir el motivo y lo devuelve sin espacios sobrantes', async () => {
    const respuesta = vi.fn();
    TestBed.inject(ConfirmacionService)
      .pedirMotivo({ titulo: '¿Anular la venta 125?', texto: 'Total $3,75', accion: 'Anular venta' })
      .subscribe(respuesta);
    await TestBed.inject(ApplicationRef).whenStable();

    await enviar('   ');
    expect(cuadro().textContent).toContain('Escribe el motivo de la anulación');
    expect(respuesta).not.toHaveBeenCalled();

    await enviar(' Se cobró dos veces ');
    await vi.waitFor(() => expect(respuesta).toHaveBeenCalledWith('Se cobró dos veces'));
  });
});
