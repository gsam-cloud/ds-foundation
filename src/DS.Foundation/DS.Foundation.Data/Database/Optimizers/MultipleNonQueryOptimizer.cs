using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.Data.Database.Optimizers
{
    /// <summary>
    /// Optimizador de ejecución de sentencias SQL que no son queries (INSERT, UPDATE, DELETE)
    /// </summary>
    /// <remarks>
    /// Preferentemente utilizar esta clase para subir registros que NO contienen campos TEXT o VARCHAR que puedan tener textos muy largos (por ejemplo observaciones)
    /// </remarks>
    public class MultipleNonQueryOptimizer
    {
        private const int READY_TO_EXECUTE_QUERY_LEN = 4096;
        private IUnitOfWork UnitOfWork;
        private Queue<string> Sentences = new Queue<string>();

        public MultipleNonQueryOptimizer(IUnitOfWork unitOfWork)
        {
            this.UnitOfWork = unitOfWork;
        }

        public void Add(string sql)
        {
            var tokens = sql.Split(new[] { ' ', '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);
            var sentence = string.Join(" ", tokens);

            this.Sentences.Enqueue(sentence);
        }

        public void Execute()
        {
            var sb = new StringBuilder();

            do
            {
                sb.Clear();

                //agregar sentencias sql al stringbuilder hasta que haya alcanzado un tamaño 
                //considerado como suficiente para enviar al Sql Server
                //Esto convierte al batch_size en variable, pero que la cantidad de caracteres enviados
                //por red al SqlServer se encuentre cercano a un valor preestablecido en READY_TO_EXECUTE_QUERY_LEN
                //de esta forma el payload del paquete enviado al SqlServer se mantiene constante.
                while (sb.Length < READY_TO_EXECUTE_QUERY_LEN)
                {
                    //mientas existan sentencias no enviadas las agrega al stringbuilder
                    if (this.Sentences.Count > 0)
                    {
                        var sql = this.Sentences.Dequeue();
                        if (sql.Length > READY_TO_EXECUTE_QUERY_LEN)
                        {
                            throw new System.Exception("Sentencia SQL demasiado grande para READY_TO_EXECUTE_QUERY_LEN");
                        }

                        sb.AppendLine(sql);
                    }
                    else
                    {
                        break;
                    }
                }

                //si hay sentencias en el stringbuilder ejecutarlas
                if (sb.Length > 0)
                {
                    this.UnitOfWork.Execute(sb.ToString());
                }

            }
            while (this.Sentences.Count > 0);

        }
    }
}
