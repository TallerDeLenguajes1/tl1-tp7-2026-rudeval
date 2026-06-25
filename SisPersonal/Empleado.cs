namespace EspacioEmpresa
{
    public enum Cargos //primer elemento = 0 e incrementa. 
                        // cargos Cargo = cargos.Auxiliar 
                        // int valorCargo = (int)Cargo; --> devuelve 0
    {
            Auxiliar,
            Administrativo,
            Ingeniero,
            Especialista,
            Investigador
    }      
          
    public class Empleado
    {
        //campos
        private string nombre;
        private string apellido;
        private DateTime fechaNacimiento;
        private char estadoCivil; //'C' = casado
        private DateTime fechaIngreso;
        private double sueldoBasico;
        private Cargos cargo;

        //constructor
        public Empleado (string nombre, string apellido, DateTime fechaNacimiento, char estadoCivil, 
                        DateTime fechaIngreso, double sueldoBasico, Cargos cargo)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.fechaNacimiento = fechaNacimiento;
            this.estadoCivil = estadoCivil;
            this.fechaIngreso = fechaIngreso;
            this.sueldoBasico = sueldoBasico;
            this.cargo = cargo;
        }

        //propiedades
        public string Nombre => nombre; //o get { return nombre;}
        public string Apellido => apellido;
        public DateTime FechaNacimiento => fechaNacimiento;
        public char EstadoCivil => estadoCivil;
        public DateTime FechaIngreso => fechaIngreso;
        public double SueldoBasico => sueldoBasico;
        public Cargos Cargo => cargo;

        //metodos
        public int Antiguedad()
        {
            int antiguedad = DateTime.Now.Year - fechaIngreso.Year;
            //controlamos que se haya cumplido el año:
            if (DateTime.Now <fechaIngreso.AddYears(antiguedad)) //le sumamos los años de antiguedad a 
                                                                //fecha Ingreso. así los dos estan en 2026 y si está meses antes, restamos
            {
               antiguedad--; 
            }

            return antiguedad;
        }

        public int EdadEmpleado()
        {
            int edad = DateTime.Now.Year - fechaNacimiento.Year;
            //controlamos que se haya cumplido el año:
            if (DateTime.Now <fechaNacimiento.AddYears(edad)) 
            {
               edad--; 
            }

            return edad;
        }

        public int AniosParaJubilarse()
        {
            int faltan = 65 - EdadEmpleado();
            if (faltan < 0) //(si el empleado tiene mas de 65 años)
            {
                faltan = 0;
            }

            return faltan;

        }

        public double CalcularSalario()
        {
            //adicional
                double adicional;
                int antiguedad = Antiguedad();

                //por antiguedad
                if (antiguedad <= 20)
                {
                    adicional = sueldoBasico * antiguedad * 0.01;
                }else
                {
                    adicional = sueldoBasico * 0.25; 
                }

                //por cargo
                if (cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)
                {
                    adicional *= 1.5; // adicional = adicional + (adicional * 0.50);
                }

                //por estado civil
                if (estadoCivil == 'C')
                {
                    adicional += 150000;
                }
                       
            //sumar adicional a sueldo
            double salario = sueldoBasico + adicional;

            return salario;
        }


    }

}

