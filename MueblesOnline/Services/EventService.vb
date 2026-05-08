Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class EventService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Sub RegisterEvent(userId As Integer, eventTypeId As Integer, detail As String)
            Dim code As Integer
            Dim message As String = ""
            _executor.ExecuteNonQuery(
                "PKG_MUE_EVENTO.PR_EVENTO_REGISTRAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_USU_USUARIO", OracleDbType.Int32, userId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_TEV_TIPO", OracleDbType.Int32, eventTypeId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_EVT_DETALLE", OracleDbType.Varchar2, detail, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub
    End Class
End Namespace
