set pagesize 200
set linesize 200
column text format a140
SELECT line, position, text
  FROM user_errors
 WHERE name = 'PKG_MUE_USUARIO'
 ORDER BY sequence;
exit
