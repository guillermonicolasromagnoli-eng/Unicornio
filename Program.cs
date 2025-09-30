namespace Primer_Parcial_29_Septiembre_2025
{
    public enum Especialidad
    {
        Programador,
        Tester,
        BaseDatos
    }
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public Empleado (int idEmpleado,string nombre, string apellido)
        {
            this.IdEmpleado = idEmpleado;
            this.Nombre = nombre;
            this.Apellido = apellido;

        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine($"[Empleado] {IdEmpleado} {Nombre} {Apellido}");
        }

    }
    public class Tecnico : Empleado
    {
        public Especialidad Especialidad { get; set; }
        public string LenguajeProgramacion { get; set; }
        public Tecnico(int idEmpleado, string nombre, string apellido, Especialidad Especialidad, string lenguaje) : base(idEmpleado, nombre, apellido)
        {
            this.Especialidad = Especialidad;
            this.LenguajeProgramacion = lenguaje;
        }
        public override void MostrarInfo()
        {
            Console.WriteLine($"[Técnico] {IdEmpleado} {Nombre} {Apellido}, Especialidad: {Especialidad}, Lenguaje: {LenguajeProgramacion}");
        }
    }
     public class Gerente : Empleado
        {
        public string UbicacionRegional { get; set; }
        public int AreasACargo { get; set; }
        public Gerente (int idEmpleado, string nombre, string apellido, string UbicacionRegional, int Areas):base(idEmpleado, nombre, apellido)
        {
        this.UbicacionRegional = UbicacionRegional;
        this.AreasACargo = Areas;
     }
     
        public override void MostrarInfo()
        {
            Console.WriteLine($"[GerenteTech] {IdEmpleado} {Nombre} {Apellido}, UbicacionRegional:{UbicacionRegional}, AreasACargo:{AreasACargo}");
        }
     }
    public class Inversor
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public double MontoInvertido { get; set; }
        public string ProyectoInteres { get; set; }

        public Inversor (string nombre, string apellido, double montoInvertido, string proyectoInteres)
        {
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.MontoInvertido = montoInvertido;
            this.ProyectoInteres = proyectoInteres;
        }
        public virtual void MostrarInfo()
        {
            Console.WriteLine($"[Inversor] {Nombre} {Apellido} {MontoInvertido} {ProyectoInteres}");
        }
    }
    public class Empresa
    {
        private List<Empleado> empleados = new List<Empleado>();
        private List<Inversor> inversores = new List<Inversor>();
        public void AgregarEmpleado(Empleado e)
        {
            empleados.Add(e);
        }
        public void AgregarInversor(Inversor i)
        {
            inversores.Add(i);
        }
        public void MostrarIntegrantes()
        {
            Console.WriteLine("-------------------------------------------Empleados-----------------------------------");
            foreach (var e in empleados)
            {
                e.MostrarInfo();
            }
            Console.WriteLine("-------------------------------------------Inversores----------------------------------");
            foreach (var i in inversores)
            {
                i.MostrarInfo();
            }
        }
        public double CalcularFondos()
        {
            return inversores.Sum(i => i.MontoInvertido);
        }   
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Empresa empresa = new Empresa();
            
            
            empresa.AgregarEmpleado(new Gerente(5, "Guillermo", "Perez", "Buenos Aires", 2));
            empresa.AgregarEmpleado(new Gerente(3, "Carlos", "Bustamante", "Brasil ",3));
            empresa.AgregarEmpleado(new Tecnico(8, "Matias", "Godoy", Especialidad.Programador, "C#"));
            empresa.AgregarEmpleado(new Tecnico(22, "Marcela", "Berge", Especialidad.Tester, "Java"));
            empresa.AgregarEmpleado(new Tecnico(13, "Lucas", "Lalogia", Especialidad.Programador, "Pyton"));
            empresa.AgregarEmpleado(new Tecnico(19, "Carla", "Bruni", Especialidad.BaseDatos, "SQL"));
            empresa.AgregarEmpleado(new Tecnico(16, "Fernando", "Romaniuk", Especialidad.Programador, "Pyton"));
            empresa.AgregarInversor(new Inversor("Marcelo", "Longobardi", 150000, "Fintech")); 
            empresa.AgregarInversor(new Inversor("Juan", "Romitel", 200000, "E-commerce"));
            empresa.AgregarInversor(new Inversor("Mirta", "Sorgue", 150000, "Blockchain"));



            empresa.MostrarIntegrantes(); //muestra todo 

            Console.WriteLine($"Fondos Totales: {empresa.CalcularFondos()}"); //muestra fondos totales
        }
    }
}
        


