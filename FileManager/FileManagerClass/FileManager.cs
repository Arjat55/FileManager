using System.IO;

namespace FileManagerClass
{
    internal abstract class FileManager
    {
        protected string ruta;
        protected FileStream fs;
        protected Estado estado = Estado.LEYENDO;

        public FileManager(string ruta)
        {
            this.ruta = ruta;
            fs = new FileStream(ruta, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        }

        public void borrarArchivo()
        {
            cerrar();
            File.Delete(ruta);
        }

        public void crearArchivo()
        {
            abrir();
        }

        public virtual void cerrar()
        {
            fs.Close();
        }

        public abstract void abrir();

        public void reabrir()
        {
            cerrar();
            abrir();
        }

        public void cambiarEstado()
        {
            cerrar();

            if (estado.Equals(Estado.ESCRIBIENDO)) estado = Estado.LEYENDO;
            else estado = Estado.ESCRIBIENDO;

            abrir();
        }

        public void irFinalArchivo()
        {
            if (estado.Equals (Estado.LEYENDO)) cambiarEstado();

            fs.Seek(0, SeekOrigin.End);
        }

        public void Seek(long offset, SeekOrigin origin)
        {
            fs.Seek(offset, origin);
        }

        public enum Estado
        {
            ESCRIBIENDO,
            LEYENDO
        }

    }
}
