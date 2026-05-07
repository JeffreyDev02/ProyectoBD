set serveroutput on
var rc refcursor
var cod number
var msg varchar2(4000)
exec PKG_MUE_PRODUCTO.PR_PRODUCTO_LISTAR(null,null,null,:rc,:cod,:msg);
print cod
print msg
print rc
exit
