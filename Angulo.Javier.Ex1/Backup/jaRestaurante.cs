using System;

namespace jaEntidades
{
    public class jaRestaurante
    {
        private int jaCampoId;
        private string jaCampoNombre;
        private string jaCampoTipoComida;
        private int jaCampoCalificacion;
        private DateTime jaCampoFechaVisita;
        private string jaCampoComentarios;

        public jaRestaurante()
        {
            jaCampoId = 0;
            jaCampoNombre = string.Empty;
            jaCampoTipoComida = string.Empty;
            jaCampoCalificacion = 0;
            jaCampoFechaVisita = DateTime.Today;
            jaCampoComentarios = string.Empty;
        }

        public int jaId
        {
            get { return jaCampoId; }
            set { jaCampoId = value; }
        }

        public string jaNombre
        {
            get { return jaCampoNombre; }
            set { jaCampoNombre = value; }
        }

        public string jaTipoComida
        {
            get { return jaCampoTipoComida; }
            set { jaCampoTipoComida = value; }
        }

        public int jaCalificacion
        {
            get { return jaCampoCalificacion; }
            set { jaCampoCalificacion = value; }
        }

        public DateTime jaFechaVisita
        {
            get { return jaCampoFechaVisita; }
            set { jaCampoFechaVisita = value; }
        }

        public string jaComentarios
        {
            get { return jaCampoComentarios; }
            set { jaCampoComentarios = value; }
        }
    }
}
