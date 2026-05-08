Imports System.Linq
Imports System.Web.Mvc

Namespace Infrastructure
    Public Module ProductEditValidation
        Public Sub ApplyBusinessRules(model As ProductEditViewModel, modelState As ModelStateDictionary, Optional validatePriceAndStock As Boolean = False)
            If Not model.CategoryId.HasValue OrElse model.CategoryId.Value <= 0 Then
                modelState.AddModelError(NameOf(ProductEditViewModel.CategoryId), "Selecciona una categoría válida.")
            End If

            If validatePriceAndStock Then
                If Not model.UnitPrice.HasValue Then
                    modelState.AddModelError(NameOf(ProductEditViewModel.UnitPrice), "Indica el precio.")
                End If
                If Not model.Stock.HasValue Then
                    modelState.AddModelError(NameOf(ProductEditViewModel.Stock), "Indica el stock.")
                End If
            End If

            If model.UnitPrice.HasValue AndAlso model.UnitPrice.Value < 0D Then
                modelState.AddModelError(NameOf(ProductEditViewModel.UnitPrice), "El precio no puede ser negativo.")
            End If

            If model.Stock.HasValue AndAlso model.Stock.Value < 0 Then
                modelState.AddModelError(NameOf(ProductEditViewModel.Stock), "El stock no puede ser negativo.")
            End If

            If model.HeightCm.HasValue AndAlso model.HeightCm.Value <= 0D Then
                modelState.AddModelError(NameOf(ProductEditViewModel.HeightCm), "El alto debe ser mayor que cero.")
            End If

            If model.WidthCm.HasValue AndAlso model.WidthCm.Value <= 0D Then
                modelState.AddModelError(NameOf(ProductEditViewModel.WidthCm), "El ancho debe ser mayor que cero.")
            End If

            If model.DepthCm.HasValue AndAlso model.DepthCm.Value <= 0D Then
                modelState.AddModelError(NameOf(ProductEditViewModel.DepthCm), "La profundidad debe ser mayor que cero.")
            End If

            If model.WeightGrams.HasValue AndAlso model.WeightGrams.Value <= 0D Then
                modelState.AddModelError(NameOf(ProductEditViewModel.WeightGrams), "El peso debe ser mayor que cero.")
            End If

            ClearMaterialValidation(modelState)
        End Sub

        ''' <summary>
        ''' Campo Material (binding: ProductMaterial) opcional; quita errores por clave y por texto del mensaje.
        ''' </summary>
        Public Sub ClearMaterialValidation(modelState As ModelStateDictionary)
            Const tokenMat = "material"
            Const tokenReq = "obligatorio"
            Dim prop = NameOf(ProductEditViewModel.ProductMaterial)

            For Each key In modelState.Keys.ToList()
                If MatchesMaterialPropertyKey(prop, key) Then
                    modelState.Remove(key)
                End If
            Next

            For Each key In modelState.Keys.ToList()
                Dim ms As ModelState = modelState(key)
                If ms.Errors Is Nothing OrElse ms.Errors.Count = 0 Then Continue For

                Dim i As Integer = ms.Errors.Count - 1
                While i >= 0 AndAlso ms.Errors.Count > 0
                    If i >= ms.Errors.Count Then i = ms.Errors.Count - 1
                    Dim mex As ModelError = ms.Errors(i)
                    Dim msg = mex.ErrorMessage
                    If String.IsNullOrWhiteSpace(msg) AndAlso mex.Exception IsNot Nothing Then msg = mex.Exception.Message
                    If msg IsNot Nothing _
                        AndAlso msg.IndexOf(tokenMat, StringComparison.OrdinalIgnoreCase) >= 0 _
                        AndAlso msg.IndexOf(tokenReq, StringComparison.OrdinalIgnoreCase) >= 0 Then
                        ms.Errors.RemoveAt(i)
                    End If
                    i -= 1
                End While
            Next
        End Sub

        Private Function MatchesMaterialPropertyKey(productMaterialProp As String, key As String) As Boolean
            If MatchesPropertyKey(productMaterialProp, key) Then Return True
            ' Claves antiguas por nombre de propiedad "Material" (binarios o vistas cacheadas).
            Return MatchesPropertyKey("Material", key)
        End Function

        Private Function MatchesPropertyKey(prop As String, key As String) As Boolean
            If String.IsNullOrWhiteSpace(key) OrElse String.IsNullOrWhiteSpace(prop) Then Return False
            If key.Equals(prop, StringComparison.OrdinalIgnoreCase) Then Return True
            If key.EndsWith("." & prop, StringComparison.OrdinalIgnoreCase) Then Return True
            Dim lastDot As Integer = key.LastIndexOf("."c)
            If lastDot >= 0 AndAlso lastDot < key.Length - 1 _
                AndAlso key.Substring(lastDot + 1).Equals(prop, StringComparison.OrdinalIgnoreCase) Then Return True
            Return False
        End Function
    End Module
End Namespace
