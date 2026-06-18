using System;
using System.Collections.Generic;

namespace EscapeRoom
{
    public enum Idioma
    {
        Espanol,
        Ingles
    }

    public static class IdiomaManager
    {
        public static Idioma IdiomaActual { get; set; } = Idioma.Espanol;

        private static readonly Dictionary<string, Dictionary<Idioma, string>> Textos = new Dictionary<string, Dictionary<Idioma, string>>
        {
            // UI y Botones
            { "TituloJuego", new Dictionary<Idioma, string> { { Idioma.Espanol, "\"El Cuervo\"" }, { Idioma.Ingles, "\"The Raven\"" } } },
            { "CreditosJuego", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Desarrollado por:\nAlexa Abigail Fraire Sandoval\n\nTECNM, Campus Monclova\nJunio, 2026" }, 
                { Idioma.Ingles, "Developed by:\nAlexa Abigail Fraire Sandoval\n\nTECNM, Campus Monclova\nJune, 2026" } 
            } },
            { "BtnIdioma", new Dictionary<Idioma, string> { { Idioma.Espanol, "🌐 ES / EN" }, { Idioma.Ingles, "🌐 EN / ES" } } },
            { "BtnArriba", new Dictionary<Idioma, string> { { Idioma.Espanol, "Arriba" }, { Idioma.Ingles, "Look Up" } } },
            { "BtnAbajo", new Dictionary<Idioma, string> { { Idioma.Espanol, "Abajo" }, { Idioma.Ingles, "Look Down" } } },
            { "BtnIzquierda", new Dictionary<Idioma, string> { { Idioma.Espanol, "Izquierda" }, { Idioma.Ingles, "Left" } } },
            { "BtnDerecha", new Dictionary<Idioma, string> { { Idioma.Espanol, "Derecha" }, { Idioma.Ingles, "Right" } } },

            // Inventario
            { "InvLlaveEscritorio", new Dictionary<Idioma, string> { { Idioma.Espanol, "🔑 Llave Escritorio: " }, { Idioma.Ingles, "🔑 Desk Key: " } } },
            { "InvPerilla", new Dictionary<Idioma, string> { { Idioma.Espanol, "⚙️ Perilla: " }, { Idioma.Ingles, "⚙️ Dial Knob: " } } },
            { "InvNota", new Dictionary<Idioma, string> { { Idioma.Espanol, "📜 Nota con Pista: " }, { Idioma.Ingles, "📜 Clue Note: " } } },
            { "InvLlaveSalida", new Dictionary<Idioma, string> { { Idioma.Espanol, "🚪 Llave Salida: " }, { Idioma.Ingles, "🚪 Exit Key: " } } },
            
            { "SiVer", new Dictionary<Idioma, string> { { Idioma.Espanol, "Sí (Ver)" }, { Idioma.Ingles, "Yes (View)" } } },
            { "SiLeer", new Dictionary<Idioma, string> { { Idioma.Espanol, "Sí (Leer)" }, { Idioma.Ingles, "Yes (Read)" } } },
            { "No", new Dictionary<Idioma, string> { { Idioma.Espanol, "No" }, { Idioma.Ingles, "No" } } },
            { "Instalada", new Dictionary<Idioma, string> { { Idioma.Espanol, "Instalada" }, { Idioma.Ingles, "Installed" } } },

            // Nombres de objetos (para títulos de MessageBox)
            { "TituloLlaveEscritorio", new Dictionary<Idioma, string> { { Idioma.Espanol, "Llave del Escritorio" }, { Idioma.Ingles, "Desk Key" } } },
            { "TituloPerilla", new Dictionary<Idioma, string> { { Idioma.Espanol, "Perilla de Combinación" }, { Idioma.Ingles, "Dial Knob" } } },
            { "TituloNota", new Dictionary<Idioma, string> { { Idioma.Espanol, "Nota con Pista" }, { Idioma.Ingles, "Clue Note" } } },
            { "TituloLlaveSalida", new Dictionary<Idioma, string> { { Idioma.Espanol, "Llave de Salida" }, { Idioma.Ingles, "Exit Key" } } },
            { "TituloObjetoObtenido", new Dictionary<Idioma, string> { { Idioma.Espanol, "Objeto Obtenido" }, { Idioma.Ingles, "Item Obtained" } } },
            { "TituloLampara", new Dictionary<Idioma, string> { { Idioma.Espanol, "Lámpara" }, { Idioma.Ingles, "Lamp" } } },
            { "TituloCajaFuerte", new Dictionary<Idioma, string> { { Idioma.Espanol, "Caja Fuerte" }, { Idioma.Ingles, "Safe" } } },
            { "TituloCajaFuerteAbierta", new Dictionary<Idioma, string> { { Idioma.Espanol, "Caja Fuerte Abierta" }, { Idioma.Ingles, "Safe Opened" } } },
            { "TituloVictoria", new Dictionary<Idioma, string> { { Idioma.Espanol, "¡Victoria!" }, { Idioma.Ingles, "Victory!" } } },
            { "TituloBustoPalas", new Dictionary<Idioma, string> { { Idioma.Espanol, "Busto de Palas Atenea" }, { Idioma.Ingles, "Bust of Pallas Athena" } } },
            { "TituloMesaLibros", new Dictionary<Idioma, string> { { Idioma.Espanol, "Mesa con Libros" }, { Idioma.Ingles, "Table with Books" } } },
            { "TituloCajonAbierto", new Dictionary<Idioma, string> { { Idioma.Espanol, "Cajón Abierto" }, { Idioma.Ingles, "Open Drawer" } } },
            { "TituloCajonCerrado", new Dictionary<Idioma, string> { { Idioma.Espanol, "Cajón Cerrado" }, { Idioma.Ingles, "Closed Drawer" } } },
            { "TituloLibroAbierto", new Dictionary<Idioma, string> { { Idioma.Espanol, "Libro Abierto" }, { Idioma.Ingles, "Open Book" } } },
            { "TituloRetratoLeonora", new Dictionary<Idioma, string> { { Idioma.Espanol, "Retrato de Leonora" }, { Idioma.Ingles, "Portrait of Leonora" } } },
            { "TituloNotaSuelo", new Dictionary<Idioma, string> { { Idioma.Espanol, "Nota" }, { Idioma.Ingles, "Note" } } },
            { "TituloPuertaSalida", new Dictionary<Idioma, string> { { Idioma.Espanol, "Puerta de Salida" }, { Idioma.Ingles, "Exit Door" } } },

            // Diálogos de Click de Inventario
            { "MsgLlaveEscritorio", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Una llave antigua de bronce. Su tamaño sugiere que abre el cajón de algún mueble, como el del escritorio." }, 
                { Idioma.Ingles, "An antique bronze key. Its size suggests it opens the drawer of some furniture, like the desk." } 
            } },
            { "MsgPerilla", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Una perilla de combinación de caja fuerte metálica. Necesita ser instalada en su eje." }, 
                { Idioma.Ingles, "A metal safe combination dial knob. It needs to be installed on its spindle." } 
            } },
            { "MsgNotaPoema", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Lees el acertijo escrito en el pedazo de pergamino:\n\n" +
                                 "\"En una medianoche de diciembre, cansado y moribundo,\n" +
                                 "el graznido del ave negra resonó por el mundo.\n" +
                                 "Si buscas abrir el cofre y terminar tu condena,\n" +
                                 "encuentra el año en que el Cuervo cantó su lúgubre pena.\n" +
                                 "Aquel año de cuatro cifras en el lomo habrás de ver,\n" +
                                 "y la llave de hierro en tus manos podrás tener.\"" }, 
                { Idioma.Ingles, "You read the riddle written on the piece of parchment:\n\n" +
                                 "\"Once upon a midnight dreary, weak and weary,\n" +
                                 "The croak of the black bird came to query.\n" +
                                 "If you wish to open the safe and break your chain,\n" +
                                 "Find the year when the Raven sang its mournful pain.\n" +
                                 "That four-digit year on the spine you shall see,\n" +
                                 "And the heavy iron key in your hands will be.\"" } 
            } },
            { "MsgLlaveSalida", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Una pesada llave de hierro. Con esto deberías poder abrir la puerta de salida y escapar." }, 
                { Idioma.Ingles, "A heavy iron key. With this you should be able to open the exit door and escape." } 
            } },

            // Diálogos de Interacción en Habitación
            // Techo - Lámpara
            { "MsgLamparaCae", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "¡Al tocar el candelabro, este oscila violentamente!\nUna llave de bronce antigua cae del candelabro y la recoges del suelo de inmediato. ¡Se ha guardado en tu inventario!" }, 
                { Idioma.Ingles, "Upon touching the chandelier, it swings violently!\nAn antique bronze key falls from the chandelier and you pick it up from the floor immediately. Saved to your inventory!" } 
            } },
            { "MsgLamparaFirme", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "El candelabro no se mueve, parece estar firme bajo la mirada vigilante de Leonora." }, 
                { Idioma.Ingles, "The chandelier does not move, it seems firm under the watchful gaze of Leonora." } 
            } },
            { "MsgLamparaSilencio", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "El candelabro cuelga en silencio y ya no se mueve." }, 
                { Idioma.Ingles, "The chandelier hangs in silence and no longer moves." } 
            } },

            // Norte - Puerta y Busto
            { "MsgPuertaEscape", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "¡La llave de hierro gira suavemente en el viejo cerrojo! La puerta cruje y se abre...\n\n¡Has escapado de la habitación!" }, 
                { Idioma.Ingles, "The iron key turns smoothly in the old lock! The door creaks open...\n\nYou have escaped the room!" } 
            } },
            { "MsgPuertaCerrada", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "La puerta está cerrada firmemente bajo llave. Necesitas encontrar una salida." }, 
                { Idioma.Ingles, "The door is locked tight. You need to find a way out." } 
            } },
            { "MsgBustoPalas", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "\"Y el Cuervo, sin alterar su postura, permanece allí sentado,\nsobre el pálido busto de Palas, justo encima de la puerta de mi alcoba...\"" }, 
                { Idioma.Ingles, "\"And the Raven, never flitting, still is sitting, still is sitting\nOn the pallid bust of Pallas just above my chamber door...\"" } 
            } },
            { "MsgMesaLibrosPista", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Sobre la mesa auxiliar, al lado del tintero, descansan tres viejos y raros libros de 'olvidada ciencia'.\nAl examinarlos con atención, notas años dorados grabados en sus lomos:\n- '1809'\n- '1845'\n- '1849'" }, 
                { Idioma.Ingles, "On the side table, next to the inkwell, rest three old and rare volumes of 'forgotten lore'.\nLooking closely, you notice golden years engraved on their spines:\n- '1809'\n- '1845'\n- '1849'" } 
            } },
            { "MsgMesaLibrosSinPista", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Sobre la mesa auxiliar, al lado del tintero, descansan tres viejos y raros libros de 'olvidada ciencia'." }, 
                { Idioma.Ingles, "On the side table, next to the inkwell, rest three old and rare volumes of 'forgotten lore'." } 
            } },

            // Oeste - Cajón y Libro
            { "MsgCajonEncontrado", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Has registrado el interior del cajón abierto y encontraste una perilla de combinación de caja fuerte. ¡Guardada en el inventario!" }, 
                { Idioma.Ingles, "You searched inside the open drawer and found a safe combination dial knob. Saved to your inventory!" } 
            } },
            { "MsgCajonVacio", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "El cajón del escritorio está abierto, pero ya no queda nada de valor dentro." }, 
                { Idioma.Ingles, "The desk drawer is open, but nothing of value remains inside." } 
            } },
            { "MsgCajonAbiertoExito", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Insertas la llave de bronce y giras el pestillo. ¡El cajón del escritorio se ha destrabado!" }, 
                { Idioma.Ingles, "You insert the bronze key and turn the lock. The desk drawer has been unlocked!" } 
            } },
            { "MsgCajonCerrado", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "El cajón central está firmemente cerrado. Parece requerir una llave pequeña." }, 
                { Idioma.Ingles, "The center drawer is locked tight. It seems to require a small key." } 
            } },
            { "MsgLibroAbierto", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Un volumen antiguo abierto en una página sombría. Un verso resalta entre las líneas doradas:\n\n" +
                                 "\"¿Hay bálsamo en Galaad? ¡Dime, te lo imploro!\"\n" +
                                 "Y el Cuervo dijo: \"Nunca más.\"\n\n" +
                                 "Un frío escalofrío te recorre; parece una advertencia de tu destino." }, 
                { Idioma.Ingles, "An antique volume open to a dark page. A verse stands out among the golden lines:\n\n" +
                                 "\"Is there—is there balm in Gilead?—tell me—tell me, I implore!\"\n" +
                                 "Quoth the Raven, \"Nevermore.\"\n\n" +
                                 "A cold shiver runs down your spine; it seems like a warning of your fate." } 
            } },

            // Sur - Cuadro y Nota
            { "MsgRetratoMovido", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Mueves a un lado el sombrío retrato de Leonora. Al inclinar el marco, un rollo de pergamino se desprende y cae al suelo de madera." }, 
                { Idioma.Ingles, "You move the dark portrait of Leonora aside. As the frame tilts, a roll of parchment slips out and falls to the wooden floor." } 
            } },
            { "MsgRetratoInclinado", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "El retrato de Leonora permanece inclinado, revelando la pared vacía detrás de él." }, 
                { Idioma.Ingles, "The portrait of Leonora remains tilted, revealing the empty wall behind it." } 
            } },
            { "MsgNotaRecogida", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Has recogido la nota enrollada del suelo. Puedes leer su contenido en cualquier momento haciendo clic en 'Nota con Pista' en tu inventario a la derecha." }, 
                { Idioma.Ingles, "You have picked up the rolled note from the floor. You can read its content anytime by clicking 'Clue Note' in your inventory on the right." } 
            } },
            { "MsgNotaYaTenes", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Ya has recogido la nota con la pista. Revisa tu inventario." }, 
                { Idioma.Ingles, "You have already picked up the clue note. Check your inventory." } 
            } },

            // Este - Caja Fuerte
            { "MsgCajaFuerteInstalada", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Colocas con éxito la perilla de combinación metálica en el eje de la caja fuerte. ¡Ahora puedes girar el dial!" }, 
                { Idioma.Ingles, "You successfully place the metal combination dial knob onto the safe's spindle. Now you can spin the dial!" } 
            } },
            { "MsgCajaFuerteEjeVacio", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Una caja fuerte empotrada en el muro de libros. Hay un eje metálico vacío donde solía ir una perilla de combinación." }, 
                { Idioma.Ingles, "A safe embedded in the wall of books. There is an empty metal spindle where a combination dial knob used to be." } 
            } },
            { "MsgCajaFuerteAbiertaExito", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "¡Clac! Los engranajes internos giran pesadamente y la compuerta se abre de par en par.\n\nEn el fondo encuentras una gran llave de hierro para la puerta de salida. ¡Guardada en el inventario!" }, 
                { Idioma.Ingles, "Clack! The internal gears turn heavily and the door swings wide open.\n\nAt the back you find a large iron key for the exit door. Saved to your inventory!" } 
            } },
            { "MsgCajaFuerteIncorrecta", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "Giras el dial... pero nada ocurre. La combinación es incorrecta." }, 
                { Idioma.Ingles, "You spin the dial... but nothing happens. The combination is incorrect." } 
            } },
            { "MsgCajaFuerteVacia", new Dictionary<Idioma, string> { 
                { Idioma.Espanol, "La caja fuerte de hierro está abierta y vacía." }, 
                { Idioma.Ingles, "The iron safe is open and empty." } 
            } },

            // InputBox
            { "InputBoxCodigo", new Dictionary<Idioma, string> { { Idioma.Espanol, "Introduce el año de combinación de cuatro dígitos:" }, { Idioma.Ingles, "Enter the four-digit combination year:" } } },
            { "InputBoxTitulo", new Dictionary<Idioma, string> { { Idioma.Espanol, "Combinación del Dial" }, { Idioma.Ingles, "Dial Combination" } } },
            { "InputBoxCancelar", new Dictionary<Idioma, string> { { Idioma.Espanol, "Cancelar" }, { Idioma.Ingles, "Cancel" } } }
        };

        public static string Obtener(string clave)
        {
            if (Textos.TryGetValue(clave, out var traducciones))
            {
                if (traducciones.TryGetValue(IdiomaActual, out var texto))
                {
                    return texto;
                }
            }
            return clave; // Si no se encuentra, retorna la clave como fallback
        }
    }
}
