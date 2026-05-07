Imports System.Globalization
Imports System.Web.Mvc

Namespace Infrastructure.Mvc
    Public Class FlexibleIntegerModelBinder
        Implements IModelBinder

        Public Function BindModel(controllerContext As ControllerContext, bindingContext As ModelBindingContext) As Object Implements IModelBinder.BindModel
            Dim key = bindingContext.ModelName
            Dim valueResult = bindingContext.ValueProvider.GetValue(key)
            If valueResult Is Nothing Then
                Return DefaultForMissing(bindingContext)
            End If

            Dim raw = valueResult.AttemptedValue
            If String.IsNullOrWhiteSpace(raw) Then
                Return DefaultForEmpty(bindingContext, key)
            End If

            Dim i As Integer
            Dim ok = Integer.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, i) OrElse
                     Integer.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, i)

            If Not ok Then
                bindingContext.ModelState.AddModelError(key, "Número entero no válido.")
                Return DefaultForParseFailure(bindingContext)
            End If

            Return i
        End Function

        Private Shared Function DefaultForMissing(ctx As ModelBindingContext) As Object
            If ctx.ModelType Is GetType(Integer?) Then Return Nothing
            Return 0
        End Function

        Private Shared Function DefaultForEmpty(ctx As ModelBindingContext, key As String) As Object
            If ctx.ModelType Is GetType(Integer?) Then Return Nothing
            ctx.ModelState.AddModelError(key, "Este campo es obligatorio.")
            Return 0
        End Function

        Private Shared Function DefaultForParseFailure(ctx As ModelBindingContext) As Object
            If ctx.ModelType Is GetType(Integer?) Then Return Nothing
            Return 0
        End Function
    End Class
End Namespace
