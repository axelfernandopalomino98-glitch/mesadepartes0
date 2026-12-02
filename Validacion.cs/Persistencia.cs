using System;
using System.IO;

namespace MesaDePartes
{
    // CLASE PERSISTENCIA
    // Guarda y lee los expedientes en un ARCHIVO DE TEXTO (expedientes.txt).
    // Una línea por expediente, con los 15 datos separados por el símbolo |
    // Se eligió texto y no binario porque se puede abrir con el Bloc de notas para revisarlo.
    public static class Persistencia
    {
        public const string ARCHIVO = "expedientes.txt";

        // Si un dato trae el símbolo |, se cambia por / para no romper la línea.
        static string Limpiar(string texto)
        {
            return texto.Replace("|", "/");
        }

        // Escribe TODOS los expedientes en el archivo (reemplaza el contenido anterior).
        public static void GuardarExpedientes()
        {
            int i;
            StreamWriter escritor;

            escritor = new StreamWriter(ARCHIVO, false);
            for (i = 1; i <= Expedientes.cantidad; i++)
            {
                escritor.WriteLine(
                    Limpiar(Expedientes.codigo[i]) + "|" +
                    Limpiar(Expedientes.nombres[i]) + "|" +
                    Limpiar(Expedientes.dni[i]) + "|" +
                    Limpiar(Expedientes.direccion[i]) + "|" +
                    Limpiar(Expedientes.departamento[i]) + "|" +
                    Limpiar(Expedientes.provincia[i]) + "|" +
                    Limpiar(Expedientes.distrito[i]) + "|" +
                    Limpiar(Expedientes.urbanizacion[i]) + "|" +
                    Limpiar(Expedientes.correo[i]) + "|" +
                    Limpiar(Expedientes.telefono[i]) + "|" +
                    Limpiar(Expedientes.informacion[i]) + "|" +
                    Limpiar(Expedientes.dependencia[i]) + "|" +
                    Limpiar(Expedientes.formaEntrega[i]) + "|" +
                    Limpiar(Expedientes.fechaHora[i]) + "|" +
                    Limpiar(Expedientes.estado[i]));
            }
            escritor.Close();
        }

        // Lee el archivo al iniciar el programa y llena los arreglos paralelos.
        // File.ReadAllLines devuelve todas las líneas del archivo en un arreglo de textos,
        // y FOREACH recorre ese arreglo línea por línea.
        // Si el archivo no existe (primera vez), no hace nada.
        public static void CargarExpedientes()
        {
            string[] lineas;
            string[] partes;

            string[] lineas = File.ReadAllLines(ARCHIVO);
            if (lineas.Length > 0 && Array.Exists(lineas, linea => linea.Contains("|")))

            for (int inicio = 0; inicio + CAMPOS_POR_EXPEDIENTE <= lineas.Length && Expedientes.cantidad < Expedientes.MAXIMO; inicio += CAMPOS_POR_EXPEDIENTE)
            {
                string[] partes = new string[CAMPOS_POR_EXPEDIENTE];
                Array.Copy(lineas, inicio, partes, 0, CAMPOS_POR_EXPEDIENTE);
                CargarExpediente(partes);
            }
        }

        static void CargarExpediente(string[] partes)
        {
            Expedientes.cantidad++;
            int i = Expedientes.cantidad;
            Expedientes.codigo[i] = partes[0];
            Expedientes.nombres[i] = partes[1];
            Expedientes.dni[i] = partes[2];
            Expedientes.direccion[i] = partes[3];
            Expedientes.departamento[i] = partes[4];
            Expedientes.provincia[i] = partes[5];
            Expedientes.distrito[i] = partes[6];
            Expedientes.urbanizacion[i] = partes[7];
            Expedientes.correo[i] = partes[8];
            Expedientes.telefono[i] = partes[9];
            Expedientes.informacion[i] = partes[10];
            Expedientes.dependencia[i] = partes[11];
            Expedientes.formaEntrega[i] = partes[12];
            Expedientes.fechaHora[i] = partes[13];
            Expedientes.estado[i] = partes[14];
        }
    }
}