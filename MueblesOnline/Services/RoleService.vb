Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class RoleService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function ListRoles(ByRef code As Integer, ByRef message As String) As List(Of KeyValuePair(Of Integer, String))
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_ROL.PR_ROL_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_FILTRO_NOMBRE", OracleDbType.Varchar2, DBNull.Value, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New KeyValuePair(Of Integer, String)(
                SafeInt(r, "ROL_ID"),
                SafeString(r, "NOMBRE")
            )).ToList()
        End Function

        Private Shared Function SafeString(row As DataRow, column As String) As String
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return ""
            Return Convert.ToString(row(column))
        End Function

        Private Shared Function SafeInt(row As DataRow, column As String) As Integer
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then Return 0
            Return Convert.ToInt32(row(column))
        End Function
    End Class
End Namespace
