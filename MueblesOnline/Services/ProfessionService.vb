Imports System.Data
Imports Oracle.ManagedDataAccess.Client
Imports MueblesOnline.Infrastructure.Oracle

Namespace Services
    Public Class ProfessionService
        Private ReadOnly _executor As OracleProcedureExecutor

        Public Sub New(connectionString As String)
            _executor = New OracleProcedureExecutor(connectionString)
        End Sub

        Public Function ListProfessions(nameFilter As String, ByRef code As Integer, ByRef message As String) As List(Of ProfessionViewModel)
            Dim dt = _executor.ExecuteReader(
                "PKG_MUE_PROFESION.PR_PROFESION_LISTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_FILTRO_NOMBRE", OracleDbType.Varchar2, nameFilter, ParameterDirection.Input)
                    cmd.Parameters.Add("O_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output
                End Sub,
                "O_CURSOR",
                code,
                message
            )

            Return dt.AsEnumerable().Select(Function(r) New ProfessionViewModel With {
                .ProfessionId = SafeInt(r, "PROFESION_ID"),
                .Name = SafeString(r, "NOMBRE"),
                .Specialty = SafeString(r, "ESPECIALIDAD"),
                .Description = SafeString(r, "DESCRIPCION")
            }).ToList()
        End Function

        Public Function GetProfession(professionId As Integer, ByRef code As Integer, ByRef message As String) As ProfessionViewModel
            Dim list = ListProfessions(Nothing, code, message)
            If code <> 0 Then
                Return Nothing
            End If
            Return list.FirstOrDefault(Function(p) p.ProfessionId = professionId)
        End Function

        Public Sub CreateProfession(model As ProfessionViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PROFESION.PR_PROFESION_INSERTAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRF_NOMBRE", OracleDbType.Varchar2, model.Name, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_ESPECIALIDAD", OracleDbType.Varchar2, ToDbValue(model.Specialty), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_DESCRIPCION", OracleDbType.Varchar2, ToDbValue(model.Description), ParameterDirection.Input)
                    cmd.Parameters.Add("O_PRF_PROFESION", OracleDbType.Int32).Direction = ParameterDirection.Output
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub UpdateProfession(model As ProfessionViewModel, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PROFESION.PR_PROFESION_ACTUALIZAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRF_PROFESION", OracleDbType.Int32, model.ProfessionId, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_NOMBRE", OracleDbType.Varchar2, model.Name, ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_ESPECIALIDAD", OracleDbType.Varchar2, ToDbValue(model.Specialty), ParameterDirection.Input)
                    cmd.Parameters.Add("P_PRF_DESCRIPCION", OracleDbType.Varchar2, ToDbValue(model.Description), ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Public Sub DeleteProfession(professionId As Integer, ByRef code As Integer, ByRef message As String)
            _executor.ExecuteNonQuery(
                "PKG_MUE_PROFESION.PR_PROFESION_ELIMINAR",
                Sub(cmd)
                    cmd.Parameters.Add("P_PRF_PROFESION", OracleDbType.Int32, professionId, ParameterDirection.Input)
                End Sub,
                code,
                message
            )
        End Sub

        Private Shared Function ToDbValue(value As String) As Object
            If String.IsNullOrWhiteSpace(value) Then
                Return DBNull.Value
            End If
            Return value.Trim()
        End Function

        Private Shared Function SafeString(row As DataRow, column As String) As String
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return String.Empty
            End If
            Return Convert.ToString(row(column))
        End Function

        Private Shared Function SafeInt(row As DataRow, column As String) As Integer
            If Not row.Table.Columns.Contains(column) OrElse row.IsNull(column) Then
                Return 0
            End If
            Return Convert.ToInt32(row(column))
        End Function
    End Class
End Namespace
