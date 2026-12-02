using System;
using System.IO;

namespace MesaDePartes
{
    public static class Persistencia
    {
        public const string ARCHIVO = "expedientes.txt";
        const int CAMPOS = 15;

        static string Limpiar(string texto)
        {
            if (texto == null) return "";
            return texto.Replace("\r", " ").Replace("\n", " ").Replace("|", "/").Trim();
        }

        public static void GuardarExpedientes()
        {
            using (StreamWriter escritor = new StreamWriter(ARCHIVO, false))
            {
                for (int i = 1; i <= Expedientes.cantidad; i++)
                {
                    escritor.WriteLine(string.Join(" | ",
                        Limpiar(Expedientes.codigo[i]),
                        Limpiar(Expedientes.nombres[i]),
                        Limpiar(Expedientes.dni[i]),
                        Limpiar(Expedientes.direccion[i]),
                        Limpiar(Expedientes.departamento[i]),
                        Limpiar(Expedientes.provincia[i]),
                        Limpiar(Expedientes.distrito[i]),
                        Limpiar(Expedientes.urbanizacion[i]),
                        Limpiar(Expedientes.correo[i]),
                        Limpiar(Expedientes.telefono[i]),
                        Limpiar(Expedientes.informacion[i]),
                        Limpiar(Expedientes.dependencia[i]),
                        Limpiar(Expedientes.formaEntrega[i]),
                        Limpiar(Expedientes.fechaHora[i]),
                        Limpiar(Expedientes.estado[i])));
                }
            }
        }

        public static void CargarExpedientes()
        {
            if (!File.Exists(ARCHIVO))
                return;

            foreach (string linea in File.ReadAllLines(ARCHIVO))
            {
                if (Expedientes.cantidad >= Expedientes.MAXIMO)
                    break;

                string[] p = linea.Split('|');
                if (p.Length != CAMPOS)
                    continue;

                int i = ++Expedientes.cantidad;
                Expedientes.codigo[i] = p[0].Trim();
                Expedientes.nombres[i] = p[1].Trim();
                Expedientes.dni[i] = p[2].Trim();
                Expedientes.direccion[i] = p[3].Trim();
                Expedientes.departamento[i] = p[4].Trim();
                Expedientes.provincia[i] = p[5].Trim();
                Expedientes.distrito[i] = p[6].Trim();
                Expedientes.urbanizacion[i] = p[7].Trim();
                Expedientes.correo[i] = p[8].Trim();
                Expedientes.telefono[i] = p[9].Trim();
                Expedientes.informacion[i] = p[10].Trim();
                Expedientes.dependencia[i] = p[11].Trim();
                Expedientes.formaEntrega[i] = p[12].Trim();
                Expedientes.fechaHora[i] = p[13].Trim();
                Expedientes.estado[i] = p[14].Trim();
            }
        }
    }
}