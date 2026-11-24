using System;
using System.Security.Cryptography;

namespace MesaDePartes
{
    // CLASE PROGRAM
    // Es el programa principal: muestra el menú y coordina a las demás clases.
    // Las funciones tienen los mismos nombres que en el PSeInt.
    public static class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // solo para que se vean las tildes

            Persistencia.CargarExpedientes(); // lee expedientes.txt (si existe)
            ControlarMenu();
        }

        // Repite el menú hasta que el usuario elige "Salir" (PSeInt: Repetir ... Hasta Que op=5)
        static void ControlarMenu()
        {
            int op;

            do
            {
                Console.WriteLine("");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("MESA DE PARTES DIGITAL - MUNICIPALIDAD DE COMAS");

                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("1. Presentar una solicitud");
                Console.WriteLine("2. Consultar mi expediente por código");
                Console.WriteLine("3. Ver todos mis expedientes por DNI");
                Console.WriteLine("4. Listar expedientes ordenados por apellidos y nombres");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("5. Salir");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Seleccione una opción:");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.White;
                // Si escriben letras en vez de un número, op queda en 0 y cae en "Opción no válida"
                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    op = 0;
                }
                switch (op)

                {
                    case 1:
                        RegistrarSolicitud();
                        break;
                    case 2:
                        ConsultarExpediente();
                        break;
                    case 3:
                        VerExpedientesPorDni();
                        break;
                    case 4:
                        ListarOrdenados();
                        break;
                    case 5:
                        Colores.Exito("Gracias por utilizar la Mesa de Partes Digital.");
                        break;
                    default:
                        Colores.Error("Opción no válida. Seleccione del 1 al 5.");
                        break;
                }
            } while (op != 5);
        }

        // Pide el texto repetidamente hasta que no esté vacío. Devuelve el texto escrito.
        static string LeerTextoNoVacio(string mensaje)
        {
            string valor;

            do
            {
                Colores.Texto(mensaje);
                valor = Console.ReadLine();
                if (valor.Length == 0)
                {
                    Colores.Error("Este dato no puede quedar vacío.");
                }
            } while (valor.Length <= 0);
            return valor;
        }
        // Muestra las 5 dependendencias mas usadas en un mini menu y obliga a elegiruna.
        // Las dependencias estan en un arreglo, la opcion elegida menos 1es su posicion en el arreglo.
        static string LeerDependencia()
        {
            string[] dependencias = {
                "Oficina de Atencion al Ciudadano, Tramites Documentario y Archivo",
                "Gerencia de Administracion Tributaria",
                "Gererncia de Gestion Territorial y Desarrollo Economico",
                "Subgerencia de Obras Privadas y Catastro",
                "Subgerencia de gestion del Riesgo de Desastres"
            };
            int i, opcion;
            for (i = 0; i < dependencias.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + dependencias[i]);
            }
            do
            {
                Console.WriteLine("Seleccione una opcioon del 1 al 5:");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }
                if (opcion < 1 || opcion > 5)
                {
                    Console.WriteLine("Opcion no valida.");
                }

            } while (opcion < 1 || opcion > 5);
            return dependencias[opcion - 1];
        }

        // Muestra las 5 dependencias en un mini menú y obliga a elegir una (no se escribe nada).
        // Las dependencias están en un ARREGLO; la opción elegida menos 1 es su posición en el arreglo.
        static string LeerDependencia()
        {
            int op;
            string dependencia = "";

            do
            {
                Console.WriteLine("");
                Colores.Titulo("MESA DE PARTES DIGITAL - MUNICIPALIDAD DE COMAS");
                Colores.Texto("1. Oficina de Atencion al Ciudadano, Trámite Documetario y Archivo");
                Colores.Texto("2. Gerencia de Administración Tributaria");
                Colores.Texto("3. Gerencia de Gestion Territorial y Desarrollo Ecónomico");
                Colores.Texto("4. Subgerencia de Obras Privadas y Catastro");
                Colores.Texto("5. Subgerencia de Gestión del Riesgo de Desastres");
                Colores.Texto("Seleccione una opción:");
                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    op = 0;
                }
                switch (op)
                {
                    case 1:
                        dependencia = "Oficina de Atencion al Ciudadano, Trámite Documetario y Archivo";
                        break;
                    case 2:
                        dependencia = "Gerencia de Administración Tributaria";
                        break;
                    case 3:
                        dependencia = "Gerencia de Gestion Territorial y Desarrollo Ecónomico";
                        break;
                    case 4:
                        dependencia = "Subgerencia de Obras Privadas y Catastro";
                        break;
                    case 5:
                        dependencia = "Subgerencia de Gestión del Riesgo de Desastres";
                        break;
                    default:
                        Colores.Error("Opcion no válida, seleccione del 1 al 5.");
                        break;
                }
            } while (op < 1 || op > 5);
            return dependencia;
        }

        static void RegistrarSolicitud()
        {
            string nuevoCodigo, nuevoNombre, nuevoDni, nuevaDireccion;
            string nuevoDepartamento, nuevaProvincia, nuevoDistrito, nuevaUrbanizacion;
            string nuevoCorreo, nuevoTelefono, nuevaInformacion, nuevaDependencia;
            string nuevaFormaEntrega = "", nuevaFechaHora;
            string entradaEntrega, otraForma;
            int fechaNumero, horaNumero, anioActual, opEntrega;
            bool valido;
            string nombreRegistrado;
            bool nombreCoincide;

            if (Expedientes.cantidad >= Expedientes.MAXIMO)
            {
                Colores.Error("No se pueden registrar más expedientes.");
            }
            else
            {
                // Fecha y hora como números (PSeInt: FechaActual() y HoraActual())
                DateTime ahora = DateTime.Now;
                fechaNumero = ahora.Year * 10000 + ahora.Month * 100 + ahora.Day;
                horaNumero = ahora.Hour * 10000 + ahora.Minute * 100 + ahora.Second;
                anioActual = fechaNumero / 10000;
                nuevoCodigo = Expedientes.GenerarCodigo(anioActual);
                Console.WriteLine("");
                Colores.Titulo("Número de registro: " + nuevoCodigo);
                Console.WriteLine("");
                Colores.Titulo("I. Funcionario responsable de entregar la información");
                Colores.Texto("Erika Julissa Otero Herrera");
                Console.WriteLine("");
                Colores.Advertencia("Coloca tu dirección real y tus datos correctos.");
                Colores.Titulo("II. Datos del solicitante");
                    nuevoNombre = LeerTextoNoVacio("Apellidos y nombres: ");
                    do
                    {
                        Colores.Texto("Documento de identidad (8 dígitos):");
                        nuevoDni = Console.ReadLine();
                        valido = Validaciones.DniValido(nuevoDni);
                        if (!valido)
                        {
                            Colores.Error("El DNI debe tener exactamente 8 dígitos y no puede ser 00000000.");
                        }
                    } while (!valido);

                    nombreRegistrado = Expedientes.BuscarNombrePorDni(nuevoDni);
                    nombreCoincide = nombreRegistrado == null || Expedientes.MismoNombre(nombreRegistrado, nuevoNombre);
                    if (!nombreCoincide)
                    {
                        Colores.Error("Este DNI ya fue registrado con otro nombre. Verifique sus datos.");
                    }

                nuevaDireccion = LeerTextoNoVacio("Av./Calle/Jr./Psj.: ");
                nuevoDepartamento = LeerTextoNoVacio("Departamento: ");
                nuevoDepartamento = LeerTextoNoVacio("Departamento: ");
                nuevaProvincia = LeerTextoNoVacio("Provincia: ");
                nuevoDistrito = LeerTextoNoVacio("Distrito: ");
                nuevaUrbanizacion = LeerTextoNoVacio("Urbanización: ");
                do
                {
                    Colores.Texto("Correo electrónico:");
                    nuevoCorreo = Console.ReadLine();
                    valido = Validaciones.CorreoValido(nuevoCorreo);
                    if (!valido)
                    {
                        Colores.Error("El correo debe contener arroba y punto.");
                    }
                } while (!valido);
                do
                {
                    Colores.Texto("Teléfono (9 dígitos):");
                    nuevoTelefono = Console.ReadLine();
                    valido = Validaciones.TelefonoValido(nuevoTelefono);
                    if (!valido)
                    {
                        Console.WriteLine("El teléfono debe tener exactamente 9 dígitos y debe de empezar con 9.");
                    }
                } while (!valido);
                Console.WriteLine("");
                Colores.Titulo("III. Información solicitada");
                Colores.Texto("Aquí tienes que explicar claramente qué documento o información quieres obtener.");
                nuevaInformacion = LeerTextoNoVacio("Información solicitada: ");
                Console.WriteLine("");
                Console.WriteLine("IV. Dependencia de la cual se requiere la información");
                Console.WriteLine("Selecciona el area municipal que posee o administra el documento que solicitas.");
                nuevaDependencia = LeerDependencia();
                Console.WriteLine("");
                Colores.Titulo("V. Forma de entrega de la información");
                Colores.Texto("1. Copia simple (reproducción física del documento)");
                Colores.Texto("2. Disquete (opción que aparece en el formulario impreso)");
                Colores.Texto("3. CD (si está disponible)");
                Colores.Texto("4. Correo electrónico");
                Colores.Texto("5. Otro");
                do
                {
                    Colores.Texto("Seleccione una opción del 1 al 5:");
                    entradaEntrega = Console.ReadLine();
                    if (entradaEntrega != "1" && entradaEntrega != "2" && entradaEntrega != "3" && entradaEntrega != "4" && entradaEntrega != "5")
                    {
                        Colores.Error("Opción no válida.");
                    }
                } while (!(entradaEntrega == "1" || entradaEntrega == "2" || entradaEntrega == "3" || entradaEntrega == "4" || entradaEntrega == "5"));
                opEntrega = Convert.ToInt32(entradaEntrega);
                switch (opEntrega)
                {
                    case 1:
                        nuevaFormaEntrega = "Copia simple";
                        break;
                    case 2:
                        nuevaFormaEntrega = "Disquete";
                        break;
                    case 3:
                        nuevaFormaEntrega = "CD";
                        break;
                    case 4:
                        nuevaFormaEntrega = "Correo electrónico";
                        break;
                    case 5:
                        otraForma = LeerTextoNoVacio("Especifique la forma de entrega: ");
                        nuevaFormaEntrega = "Otro: " + otraForma;
                        break;
                }
                nuevaFechaHora = Expedientes.FormatearFechaHora(fechaNumero, horaNumero);

                // Guardar en los arreglos paralelos: todos en la misma posición "cantidad"
                Expedientes.cantidad = Expedientes.cantidad + 1;
                Expedientes.codigo[Expedientes.cantidad] = nuevoCodigo;
                Expedientes.nombres[Expedientes.cantidad] = nuevoNombre;
                Expedientes.dni[Expedientes.cantidad] = nuevoDni;
                Expedientes.direccion[Expedientes.cantidad] = nuevaDireccion;
                Expedientes.departamento[Expedientes.cantidad] = nuevoDepartamento;
                Expedientes.provincia[Expedientes.cantidad] = nuevaProvincia;
                Expedientes.distrito[Expedientes.cantidad] = nuevoDistrito;
                Expedientes.urbanizacion[Expedientes.cantidad] = nuevaUrbanizacion;
                Expedientes.correo[Expedientes.cantidad] = nuevoCorreo;
                Expedientes.telefono[Expedientes.cantidad] = nuevoTelefono;
                Expedientes.informacion[Expedientes.cantidad] = nuevaInformacion;
                Expedientes.dependencia[Expedientes.cantidad] = nuevaDependencia;
                Expedientes.formaEntrega[Expedientes.cantidad] = nuevaFormaEntrega;
                Expedientes.fechaHora[Expedientes.cantidad] = nuevaFechaHora;
                Expedientes.estado[Expedientes.cantidad] = "Pendiente";

                // Guardar en el archivo para no perder el trámite al cerrar el programa
                Persistencia.GuardarExpedientes();
                Colores.Exito("Datos registrados correctamente.");

                Console.WriteLine("");
                Colores.Exito("===== CARGO DE RECEPCIÓN =====");
                Colores.Texto("Número de registro: " + Expedientes.codigo[Expedientes.cantidad]);
                Colores.Texto("Fecha y hora: " + Expedientes.fechaHora[Expedientes.cantidad]);
                Colores.Texto("Solicitante: " + Expedientes.nombres[Expedientes.cantidad]);
                Colores.Texto("DNI: " + Expedientes.dni[Expedientes.cantidad]);
                Colores.Texto("Información solicitada: " + Expedientes.informacion[Expedientes.cantidad]);
                Colores.Texto("Estado: " + Expedientes.estado[Expedientes.cantidad]);
                Colores.Texto("Se enviaría una confirmación a " + Expedientes.correo[Expedientes.cantidad] + ".");
            }
        }

        // Pide un código válido, lo busca con búsqueda binaria y muestra el expediente.
        static void ConsultarExpediente()
        {
            string codigoBuscado;
            int posicion;
            bool valido;

            do
            {
                Colores.Texto("Ingrese el código (EXP-AAAA-NNNNN):");
                codigoBuscado = Console.ReadLine();
                valido = Validaciones.CodigoValido(codigoBuscado);
                if (!valido)
                {
                    Colores.Error("Formato incorrecto. Ejemplo: EXP-2026-00001.");
                }
            } while (!valido);
            posicion = Busqueda.BusquedaBinaria(codigoBuscado);
            if (posicion == 0)
            {
                Colores.Advertencia("Expediente no encontrado.");
            }
            else
            {
                Expedientes.MostrarExpediente(posicion);
            }
        }

        // Búsqueda lineal: recorre todos los expedientes y muestra los que tienen ese DNI.
        // Un mismo DNI puede tener varios expedientes.
        static void VerExpedientesPorDni()
        {
            string dniBuscado;
            int i, encontrados;
            bool valido;

            do
            {
                Colores.Texto("Ingrese su DNI (8 dígitos):");
                dniBuscado = Console.ReadLine();
                valido = Validaciones.DniValido(dniBuscado);
                if (!valido)
                {
                    Colores.Error("El DNI debe tener exactamente 8 dígitos y no puede ser 00000000.");
                }
            } while (!valido);
            encontrados = 0;
            Colores.Exito("Total de expedientes con este DNI: " + Expedientes.ContarPorDni(dniBuscado));
            for (i = 1; i <= Expedientes.cantidad; i++)
            {
                if (Expedientes.dni[i] == dniBuscado)
                {
                    encontrados = encontrados + 1;
                    Console.WriteLine("");
                    Colores.Titulo("Expediente " + encontrados);
                    Expedientes.MostrarExpediente(i);
                }
            }
            if (encontrados == 0)
            {
                Colores.Advertencia("No se encontraron expedientes asociados a ese DNI.");
            }
        }

        // Ordena con el método de la burbuja y muestra la lista por apellidos y nombres.
        static void ListarOrdenados()
        {
            int[] orden = new int[Expedientes.MAXIMO + 1];
            int i;

            if (Expedientes.cantidad == 0)
            {
                Colores.Advertencia("No hay expedientes registrados.");
            }
            else
            {
                Ordenamiento.OrdenarPorNombres(orden);
                Console.WriteLine("");
                Colores.Titulo("EXPEDIENTES ORDENADOS POR APELLIDOS Y NOMBRES");
                for (i = 1; i <= Expedientes.cantidad; i++)
                {
                    Colores.Texto(Expedientes.nombres[orden[i]] + " | " + Expedientes.codigo[orden[i]]
                        + " | " + Expedientes.fechaHora[orden[i]] + " | " + Expedientes.estado[orden[i]]);
                }
            }
        }
    }
}