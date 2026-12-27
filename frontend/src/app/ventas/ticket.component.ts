import { CurrencyPipe, DatePipe } from '@angular/common';
import {
  Component,
  ElementRef,
  OnInit,
  effect,
  inject,
  input,
  numberAttribute,
  signal,
  viewChild,
} from '@angular/core';
import { MatButton, MatButtonModule } from '@angular/material/button';
import { Router } from '@angular/router';
import { mensajeDeError } from '../compartido/errores';
import { VentaApiService } from './venta-api.service';
import { TicketDTO } from './venta.dto';

/** Ticket de una venta registrada (RF-20). */
@Component({
  selector: 'app-ticket',
  imports: [CurrencyPipe, DatePipe, MatButtonModule],
  templateUrl: './ticket.component.html',
  styleUrl: './ticket.component.scss',
})
export class TicketComponent implements OnInit {
  private readonly ventaApi = inject(VentaApiService);
  private readonly router = inject(Router);
  private readonly botonNueva = viewChild<MatButton, ElementRef<HTMLButtonElement>>('botonNueva', {
    read: ElementRef,
  });

  /** Número de la venta, tomado de la ruta. */
  readonly id = input.required({ transform: numberAttribute });

  protected readonly ticket = signal<TicketDTO | null>(null);
  protected readonly mensajeError = signal('');

  constructor() {
    // Con el foco en el botón, Enter empieza otra venta.
    effect(() => this.botonNueva()?.nativeElement.focus());
  }

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.mensajeError.set('');
    this.ventaApi.obtenerTicket(this.id()).subscribe({
      next: (ticket) => this.ticket.set(ticket),
      error: (error: unknown) => this.mensajeError.set(mensajeDeError(error)),
    });
  }

  imprimir(): void {
    window.print();
  }

  protected nuevaVenta(): void {
    void this.router.navigateByUrl('/venta');
  }
}
