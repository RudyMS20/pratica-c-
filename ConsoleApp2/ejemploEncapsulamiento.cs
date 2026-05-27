// var iteradordeLista = new iteradorDeLista();
// iteradordeLista.Lista = new List<int>(){1, 2, 3};
//
// iteradordeLista.Lista = null;
// iteradordeLista.escribirLista();
// Console.Read();
//
// class iteradorDeLista
// {
//     public iteradorDeLista()
//     {
//         _Lista = new List<int>();
//     }
//     
//     private List<int> _Lista;
//
//     public List<int> Lista
//     {
//         get
//         {
//             return _Lista;
//         }
//         set
//         {
//             if (value != null)
//             {
//                 _Lista = value;
//             }
//             else
//             {
//                 Lista = new List<int>();
//             }
//         }
//     }
//
//     public void escribirLista()
//     {
//         foreach (var item in _Lista)
//         {
//             Console.WriteLine(item);
//         }
//     }
// }
//
