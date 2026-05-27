// var miniMensaje = new EnviarMiniMensaje();
// var enviarCorreo = new EnviarCorreo();
// Enviar(miniMensaje, "prueba");
// Enviar(enviarCorreo, "prueba2");
//
// Console.Read();
//
// static void Enviar(IEnviadorMensaje mensajero, string mensaje)
// {
//     mensajero.EnviarMensaje(mensaje);
// }
//
// interface IEnviadorMensaje
// {
//     void EnviarMensaje(string mensaje);
// }
//
// class EnviarMiniMensaje : IEnviadorMensaje
// {
//     public void EnviarMensaje(string mensaje)
//     {
//         Console.WriteLine("Enviando minimensaje");
//     }
//
//     public string cualquierMetodo()
//     {
//         return "Lo que sea";
//     }
// }
//
// class EnviarCorreo : IEnviadorMensaje
// {
//     public void EnviarMensaje(string mensaje)
//     {
//         Console.WriteLine("Enviando correo");
//     }
// }
//
