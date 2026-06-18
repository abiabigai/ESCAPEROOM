using System;

namespace EscapeRoom
{
    public enum Direccion
    {
        Norte,
        Este,
        Sur,
        Oeste,
        Techo
    }

    public sealed class EstadoJuego
    {
        // Inventario
        public bool TieneLlaveEscritorio { get; set; }
        public bool TienePerilla { get; set; }
        public bool TieneNota { get; set; }
        public bool TieneLlaveSalida { get; set; }

        // Estado de la habitación y objetos
        public bool LamparaMovida { get; set; }
        public bool CajonEscritorioAbierto { get; set; }
        public bool CuadroMovido { get; set; }
        public bool PerillaColocada { get; set; }
        public bool CajaFuerteAbierta { get; set; }
        public bool PuertaSalidaAbierta { get; set; }

        // Direcciones
        public Direccion DireccionActual { get; set; }
        public Direccion DireccionPrevia { get; set; }

        public EstadoJuego()
        {
            DireccionActual = Direccion.Norte;
            DireccionPrevia = Direccion.Norte;

            TieneLlaveEscritorio = false;
            TienePerilla = false;
            TieneNota = false;
            TieneLlaveSalida = false;

            LamparaMovida = false;
            CajonEscritorioAbierto = false;
            CuadroMovido = false;
            PerillaColocada = false;
            CajaFuerteAbierta = false;
            PuertaSalidaAbierta = false;
        }

        public void Reiniciar()
        {
            DireccionActual = Direccion.Norte;
            DireccionPrevia = Direccion.Norte;

            TieneLlaveEscritorio = false;
            TienePerilla = false;
            TieneNota = false;
            TieneLlaveSalida = false;

            LamparaMovida = false;
            CajonEscritorioAbierto = false;
            CuadroMovido = false;
            PerillaColocada = false;
            CajaFuerteAbierta = false;
            PuertaSalidaAbierta = false;
        }
    }
}
