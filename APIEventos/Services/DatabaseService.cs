using APIEventos.Dto;
using Microsoft.Data.SqlClient;
using System.Data;

namespace APIEventos.Services
{
    public class DatabaseService
    {
        private readonly IConfiguration _configuration;
        private string? DEFAULT_CONNECTION;
        public DatabaseService(IConfiguration configuration)
        {
            _configuration = configuration;
            DEFAULT_CONNECTION = "BD_EventosConnectionString";
        }

        //crear metodo para insertar bulk
        public async Task ExecuteBulkAsync(DataTable source, string storedProcedure, string queryToCopy, string copyTableName = "#copyTable", string connectionString = null)
        {

            using var conn = new SqlConnection(_configuration.GetConnectionString(connectionString ?? DEFAULT_CONNECTION));
            await conn.OpenAsync();

            //iniciar la transaccion
            using var trans = conn.BeginTransaction();

            try
            {
                //crear tabla temporal de mi tabla destino
                var createdTemplateCmd = new SqlCommand(queryToCopy, conn, trans);
                await createdTemplateCmd.ExecuteNonQueryAsync();

                //hacer bulk a la tabla temporal
                using var bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, trans);
                bulkCopy.DestinationTableName = copyTableName;
                await bulkCopy.WriteToServerAsync(source);

                //evaluar la información para evitar duplicidad en el catálogo e insertarla o act...
                var spComm = new SqlCommand(storedProcedure, conn, trans);
                spComm.CommandType = CommandType.StoredProcedure;

                await spComm.ExecuteNonQueryAsync();

                //ejecutar commit tran
                await trans.CommitAsync();


            }
            catch (Exception ex)
            {
                if (trans.Connection != null)
                    await trans.RollbackAsync();
                throw new Exception(ex.Message);

            }


        }

        public async Task QueryTransactionAsync(string storedProcedure, Dictionary<string, object> parms = null, string connectionString = null)
        {

            using var conn = new SqlConnection(_configuration.GetConnectionString(connectionString ?? DEFAULT_CONNECTION));
            await conn.OpenAsync();
            using var trans = conn.BeginTransaction();
            try
            {
                //hacer bulk directo a la tabla destino
                using var cmd = new SqlCommand(storedProcedure, conn, trans);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                //agregar los parametros
                if (parms != null && parms.Count > 0)
                {
                    foreach (var parm in parms)
                    {
                        cmd.Parameters.AddWithValue(parm.Key, parm.Value ?? DBNull.Value);
                    }
                }

                await cmd.ExecuteNonQueryAsync();

                //ejecutar commit tran
                await trans.CommitAsync();
            }
            catch (Exception ex)
            {
                if (trans.Connection != null)
                    await trans.RollbackAsync();
                throw;
            }



        }


        public async Task ExecuteBulkAsyncDirect(DataTable source, string targetTable, string connectionString = null)
        {
            using var conn = new SqlConnection(_configuration.GetConnectionString(connectionString ?? DEFAULT_CONNECTION));
            await conn.OpenAsync();

            //iniciar la transaccion
            using var trans = conn.BeginTransaction();
            try
            {
                //hacer bulk directo a la tabla destino
                using var bulkCopy = new SqlBulkCopy(conn, SqlBulkCopyOptions.Default, trans);
                bulkCopy.DestinationTableName = targetTable;
                await bulkCopy.WriteToServerAsync(source);
                //ejecutar commit tran
                await trans.CommitAsync();
            }
            catch (Exception ex)
            {

                if (trans.Connection != null)
                    await trans.RollbackAsync();
                throw new Exception(ex.Message);

            }

        }
    }
}
