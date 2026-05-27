// var enviadorMensajeDependencia = FactoriaEnviadorMensaje.Factoria("sms");
// var enviadorMensaje = new EnviadorMensaje(enviadorMensajeDependencia);
// enviadorMensaje.EnviarMenaje("un mensaje");
// Console.Read();
//
// public static class FactoriaEnviadorMensaje
// {
//     public static IEnviadorMensaje Factoria(string parametro)
//     {
//         if (parametro == "sms")
//         {
//             return new EnviarMiniMensaje();
//         }
//         else if (parametro == "correo")
//         {
//             return  new EnviarCorreo();
//         }
//
//         throw new ApplicationException();
//     }
// }
//
// public class EnviadorMensaje
// {
//     public EnviadorMensaje()
//     {
//         _enviadorMensaje = new EnviarCorreo();
//     }
//     public EnviadorMensaje(IEnviadorMensaje enviadorMensaje)
//     {
//         _enviadorMensaje = enviadorMensaje;
//     }
//     
//     public IEnviadorMensaje ImplementacionEnviadorMensaje { get; set; }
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
