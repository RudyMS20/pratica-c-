// var persona = new Persona(){Nombre = "Antonio"};
//
// //Tipo de referencia
// Console.WriteLine("--Tipo de referencia--");
// Console.WriteLine("Previo al cambio");
// Console.WriteLine(persona.Nombre);
// EditarPersona(persona, "Robert");
// Console.WriteLine("Despues del cambio");
// Console.WriteLine(persona.Nombre);
//
// Console.WriteLine("");
//
// //Tipo de valor
// Console.WriteLine("--Tipo de valor");
// Console.WriteLine("Previo al cambio");
// int edad = 9;
// Console.WriteLine(edad);
// EditarEdad(ref edad, 19);
// Console.WriteLine("Despues del cambio");
// Console.WriteLine(edad);
//
// Console.Read();
//
// static void EditarPersona(Persona persona, string nuevoNombre)
// {
//     persona.Nombre = nuevoNombre;
// }
//
// static void EditarEdad(ref int edadActual, int nuevaEdad)
// {
//     edadActual = nuevaEdad;
// }
// class Persona
// {
//     public String Nombre { get; set; }
// }