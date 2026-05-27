// var enviadorSMS = new EnviarMiniMensaje();
// var enviadorMensaje = new EnviadorMensaje(enviadorSMS);
// enviadorMensaje.EnviarMenaje("Mensaje");
// Console.Read();
//
// public class EnviadorMensaje
// {
//     public EnviadorMensaje(IEnviadorMensaje enviadorMensaje)
//     {
//         _enviadorMensaje = enviadorMensaje;
//     }
//     
//     private IEnviadorMensaje _enviadorMensaje;
//
//     public void EnviarMenaje(string mensaje)
//     {
//         _enviadorMensaje.EnviarMensaje(mensaje);
//     }
// }
//
// public interface IEnviadorMensaje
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
