using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace dominio3
{
    public class Trainee
    {
        public int Id {  get; set; }
        public string Email { get; set; }
        public string Pass {  get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime FechaNac {  get; set; }
        public string imgPerfil { get; set; }
        public bool Admin {  get; set; }

    }
}
