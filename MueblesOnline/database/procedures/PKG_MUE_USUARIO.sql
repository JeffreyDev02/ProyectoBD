-- =============================================================================
-- Paquete PL/SQL (Oracle 21c)
-- Entidad   : MUE_USUARIO
-- Referencia: Docs/DDL_MUEBLERIA.sql
-- Propósito : CRUD y autenticación de usuarios de aplicación.
-- Ejecutar conectado al esquema MUEBLERIA.
-- =============================================================================

CREATE OR REPLACE PACKAGE PKG_MUE_USUARIO AS

  PROCEDURE PR_USUARIO_INSERTAR (
    P_ROL_ROL                 IN NUMBER,
    P_TDC_TIPO_DOCUMENTO      IN NUMBER,
    P_PRF_PROFESION           IN NUMBER,
    P_USU_LOGIN               IN VARCHAR2,
    P_USU_PASSWORD_HASH       IN VARCHAR2,
    P_USU_ACTIVO              IN NUMBER,
    P_USU_NUMERO_DOCUMENTO    IN NUMBER,
    P_USU_PRIMER_NOMBRE       IN VARCHAR2,
    P_USU_SEGUNDO_NOMBRE      IN VARCHAR2,
    P_USU_PRIMER_APELLIDO     IN VARCHAR2,
    P_USU_SEGUNDO_APELLIDO    IN VARCHAR2,
    P_USU_FECHA_DE_NACIMIENTO IN DATE,
    P_USU_TELEFONO_RESIDENCIA IN NUMBER,
    P_USU_TELEFONO_CELULAR    IN NUMBER,
    P_USU_ZONA                IN NUMBER,
    P_USU_MUNICIPIO           IN VARCHAR2,
    P_USU_DEPARTAMENTO        IN VARCHAR2,
    P_USU_CIUDAD              IN VARCHAR2,
    P_USU_PAIS                IN VARCHAR2,
    P_USU_CORREO              IN VARCHAR2,
    P_USU_NIT                 IN NUMBER,
    O_USU_USUARIO             OUT NUMBER,
    O_COD_RET                 OUT NUMBER,
    O_MSG                     OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_ACTUALIZAR (
    P_USU_USUARIO             IN NUMBER,
    P_ROL_ROL                 IN NUMBER,
    P_TDC_TIPO_DOCUMENTO      IN NUMBER,
    P_PRF_PROFESION           IN NUMBER,
    P_USU_LOGIN               IN VARCHAR2,
    P_USU_NUMERO_DOCUMENTO    IN NUMBER,
    P_USU_PRIMER_NOMBRE       IN VARCHAR2,
    P_USU_SEGUNDO_NOMBRE      IN VARCHAR2,
    P_USU_PRIMER_APELLIDO     IN VARCHAR2,
    P_USU_SEGUNDO_APELLIDO    IN VARCHAR2,
    P_USU_FECHA_DE_NACIMIENTO IN DATE,
    P_USU_TELEFONO_RESIDENCIA IN NUMBER,
    P_USU_TELEFONO_CELULAR    IN NUMBER,
    P_USU_ZONA                IN NUMBER,
    P_USU_MUNICIPIO           IN VARCHAR2,
    P_USU_DEPARTAMENTO        IN VARCHAR2,
    P_USU_CIUDAD              IN VARCHAR2,
    P_USU_PAIS                IN VARCHAR2,
    P_USU_CORREO              IN VARCHAR2,
    P_USU_NIT                 IN NUMBER,
    O_COD_RET                 OUT NUMBER,
    O_MSG                     OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_CAMBIAR_ESTADO (
    P_USU_USUARIO IN NUMBER,
    P_USU_ACTIVO  IN NUMBER,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_LOGIN (
    P_USU_LOGIN         IN VARCHAR2,
    P_USU_PASSWORD_HASH IN VARCHAR2,
    O_CURSOR            OUT SYS_REFCURSOR,
    O_COD_RET           OUT NUMBER,
    O_MSG               OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_PERFIL_ACTUALIZAR (
    P_USU_USUARIO             IN NUMBER,
    P_USU_PRIMER_NOMBRE       IN VARCHAR2,
    P_USU_SEGUNDO_NOMBRE      IN VARCHAR2,
    P_USU_PRIMER_APELLIDO     IN VARCHAR2,
    P_USU_SEGUNDO_APELLIDO    IN VARCHAR2,
    P_USU_CORREO              IN VARCHAR2,
    P_USU_TELEFONO_RESIDENCIA IN NUMBER,
    P_USU_TELEFONO_CELULAR    IN NUMBER,
    P_USU_ZONA                IN NUMBER,
    P_USU_MUNICIPIO           IN VARCHAR2,
    P_USU_DEPARTAMENTO        IN VARCHAR2,
    P_USU_CIUDAD              IN VARCHAR2,
    P_USU_PAIS                IN VARCHAR2,
    O_COD_RET                 OUT NUMBER,
    O_MSG                     OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_CAMBIAR_PASSWORD (
    P_USU_USUARIO       IN NUMBER,
    P_PASSWORD_ACTUAL   IN VARCHAR2,
    P_PASSWORD_NUEVO    IN VARCHAR2,
    O_COD_RET           OUT NUMBER,
    O_MSG               OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_OBTENER (
    P_USU_USUARIO IN NUMBER,
    O_CURSOR      OUT SYS_REFCURSOR,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  );

  -- Mismo conjunto de columnas que PR_USUARIO_OBTENER, sin filtrar por tipo cliente (para perfil web de admin o cliente).
  PROCEDURE PR_USUARIO_MI_PERFIL_OBTENER (
    P_USU_USUARIO IN NUMBER,
    O_CURSOR      OUT SYS_REFCURSOR,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_LISTAR (
    P_DOCUMENTO_TEXTO IN VARCHAR2 DEFAULT NULL,
    P_NOMBRE          IN VARCHAR2 DEFAULT NULL,
    P_EMAIL           IN VARCHAR2 DEFAULT NULL,
    O_CURSOR          OUT SYS_REFCURSOR,
    O_COD_RET         OUT NUMBER,
    O_MSG             OUT VARCHAR2
  );

  PROCEDURE PR_USUARIO_ELIMINAR (
    P_USU_USUARIO IN NUMBER,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  );

  PROCEDURE PR_PROFESION_LISTAR (
    O_CURSOR  OUT SYS_REFCURSOR,
    O_COD_RET OUT NUMBER,
    O_MSG     OUT VARCHAR2
  );

END PKG_MUE_USUARIO;
/

CREATE OR REPLACE PACKAGE BODY PKG_MUE_USUARIO AS

  C_OK    CONSTANT NUMBER := 0;
  C_ERR   CONSTANT NUMBER := 1;
  C_NOFND CONSTANT NUMBER := 2;

  -- USU_TIPO_USUARIO en MUE_USUARIO (alinear con app: Muebles:UserTypeClient / Muebles:UserTypeAdmin).
  C_TIPO_CLIENTE CONSTANT VARCHAR2(1 CHAR) := 'C';
  C_TIPO_ADMIN   CONSTANT VARCHAR2(1 CHAR) := 'A';

  FUNCTION FN_EXISTE_ROL (P_ROL IN NUMBER) RETURN NUMBER IS
    V_N NUMBER;
  BEGIN
    IF P_ROL IS NULL THEN
      RETURN 1;
    END IF;
    SELECT COUNT(1) INTO V_N FROM MUE_ROL WHERE ROL_Rol = P_ROL;
    RETURN V_N;
  END;

  FUNCTION FN_EXISTE_TIPO_DOC (P_TDC IN NUMBER) RETURN NUMBER IS
    V_N NUMBER;
  BEGIN
    SELECT COUNT(1) INTO V_N FROM MUE_TIPO_DOCUMENTO WHERE TDC_Tipo_Documento = P_TDC;
    RETURN V_N;
  END;

  -- Persona jurídica/NIT por catálogo: el texto del tipo debe contener NIT (no depender del id numérico).
  FUNCTION FN_TIPO_DOC_ES_NIT (P_TDC IN NUMBER) RETURN NUMBER IS
    V_N NUMBER;
  BEGIN
    IF P_TDC IS NULL THEN
      RETURN 0;
    END IF;
    SELECT COUNT(1) INTO V_N
      FROM MUE_TIPO_DOCUMENTO
     WHERE TDC_Tipo_Documento = P_TDC
       AND INSTR(UPPER(TRIM(NVL(TDC_Tipo, ''))), 'NIT') > 0;
    RETURN CASE WHEN V_N > 0 THEN 1 ELSE 0 END;
  END;

  FUNCTION FN_EXISTE_PROF (P_PRF IN NUMBER) RETURN NUMBER IS
    V_N NUMBER;
  BEGIN
    IF P_PRF IS NULL THEN
      RETURN 1;
    END IF;
    SELECT COUNT(1) INTO V_N FROM MUE_PROFESION WHERE PRF_Profesion = P_PRF;
    RETURN V_N;
  END;

  PROCEDURE PR_USUARIO_INSERTAR (
    P_ROL_ROL                 IN NUMBER,
    P_TDC_TIPO_DOCUMENTO      IN NUMBER,
    P_PRF_PROFESION           IN NUMBER,
    P_USU_LOGIN               IN VARCHAR2,
    P_USU_PASSWORD_HASH       IN VARCHAR2,
    P_USU_ACTIVO              IN NUMBER,
    P_USU_NUMERO_DOCUMENTO    IN NUMBER,
    P_USU_PRIMER_NOMBRE       IN VARCHAR2,
    P_USU_SEGUNDO_NOMBRE      IN VARCHAR2,
    P_USU_PRIMER_APELLIDO     IN VARCHAR2,
    P_USU_SEGUNDO_APELLIDO    IN VARCHAR2,
    P_USU_FECHA_DE_NACIMIENTO IN DATE,
    P_USU_TELEFONO_RESIDENCIA IN NUMBER,
    P_USU_TELEFONO_CELULAR    IN NUMBER,
    P_USU_ZONA                IN NUMBER,
    P_USU_MUNICIPIO           IN VARCHAR2,
    P_USU_DEPARTAMENTO        IN VARCHAR2,
    P_USU_CIUDAD              IN VARCHAR2,
    P_USU_PAIS                IN VARCHAR2,
    P_USU_CORREO              IN VARCHAR2,
    P_USU_NIT                 IN NUMBER,
    O_USU_USUARIO             OUT NUMBER,
    O_COD_RET                 OUT NUMBER,
    O_MSG                     OUT VARCHAR2
  ) IS
    V_N NUMBER;
  BEGIN
    O_COD_RET     := C_ERR;
    O_MSG         := NULL;
    O_USU_USUARIO := NULL;

    IF TRIM(P_USU_LOGIN) IS NULL THEN
      O_MSG := 'El login es obligatorio.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PASSWORD_HASH) IS NULL THEN
      O_MSG := 'La contraseña (hash) es obligatoria.';
      RETURN;
    END IF;

    IF P_TDC_TIPO_DOCUMENTO IS NULL THEN
      O_MSG := 'El tipo de documento es obligatorio.';
      RETURN;
    END IF;

    IF P_USU_NUMERO_DOCUMENTO IS NULL THEN
      O_MSG := 'El número de documento es obligatorio.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PRIMER_NOMBRE) IS NULL OR TRIM(P_USU_PRIMER_APELLIDO) IS NULL OR TRIM(P_USU_CORREO) IS NULL THEN
      O_MSG := 'Nombre, primer apellido y correo son obligatorios.';
      RETURN;
    END IF;

    IF TRIM(P_USU_CORREO) IS NULL THEN
      O_MSG := 'El correo es obligatorio.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PAIS) IS NULL THEN
      O_MSG := 'El país es obligatorio.';
      RETURN;
    END IF;

    IF P_USU_ACTIVO IS NULL OR P_USU_ACTIVO NOT IN (0, 1) THEN
      O_MSG := 'El estado activo debe ser 0 o 1.';
      RETURN;
    END IF;

    IF FN_EXISTE_TIPO_DOC(P_TDC_TIPO_DOCUMENTO) = 0 THEN
      O_MSG := 'El tipo de documento no existe.';
      RETURN;
    END IF;

    IF FN_EXISTE_ROL(P_ROL_ROL) = 0 THEN
      O_MSG := 'El rol indicado no existe.';
      RETURN;
    END IF;

    IF FN_EXISTE_PROF(P_PRF_PROFESION) = 0 THEN
      O_MSG := 'La profesión indicada no existe.';
      RETURN;
    END IF;

    -- Regla PDF: persona jurídica (tipo NIT en catálogo) requiere NIT.
    IF FN_TIPO_DOC_ES_NIT(P_TDC_TIPO_DOCUMENTO) = 1 AND P_USU_NIT IS NULL THEN
      O_MSG := 'Para persona jurídica se debe registrar NIT.';
      RETURN;
    END IF;

    SELECT COUNT(1)
      INTO V_N
      FROM MUE_USUARIO
     WHERE UPPER(TRIM(USU_Login)) = UPPER(TRIM(P_USU_LOGIN));
    IF V_N > 0 THEN
      O_MSG := 'El usuario (login) ya está registrado.';
      RETURN;
    END IF;

    SELECT COUNT(1)
      INTO V_N
      FROM MUE_USUARIO
     WHERE TDC_Tipo_Documento = P_TDC_TIPO_DOCUMENTO
       AND USU_Numero_Documento = P_USU_NUMERO_DOCUMENTO;
    IF V_N > 0 THEN
      O_MSG := 'El número de documento ya está registrado para el tipo de documento seleccionado.';
      RETURN;
    END IF;

    SELECT COUNT(1)
      INTO V_N
      FROM MUE_USUARIO
     WHERE UPPER(TRIM(USU_Correo)) = UPPER(TRIM(P_USU_CORREO));
    IF V_N > 0 THEN
      O_MSG := 'El correo electrónico ya está registrado.';
      RETURN;
    END IF;

    IF P_USU_NIT IS NOT NULL THEN
      SELECT COUNT(1)
        INTO V_N
        FROM MUE_USUARIO
       WHERE USU_Nit = P_USU_NIT;
      IF V_N > 0 THEN
        O_MSG := 'El NIT ya está registrado.';
        RETURN;
      END IF;
    END IF;

    INSERT INTO MUE_USUARIO (
      ROL_Rol,
      TDC_Tipo_Documento,
      PRF_Profesion,
      USU_Login,
      USU_Password_Hash,
      USU_Activo,
      USU_Numero_Documento,
      USU_Primer_Nombre,
      USU_Segundo_Nombre,
      USU_Primer_Apellido,
      USU_Segundo_Apellido,
      USU_Fecha_De_Nacimiento,
      USU_Telefono_Residencia,
      USU_Telefono_Celular,
      USU_Zona,
      USU_Municipio,
      USU_Departamento,
      USU_Ciudad,
      USU_Pais,
      USU_Correo,
      USU_Nit,
      USU_Created_At
    ) VALUES (
      P_ROL_ROL,
      P_TDC_TIPO_DOCUMENTO,
      P_PRF_PROFESION,
      TRIM(P_USU_LOGIN),
      TRIM(P_USU_PASSWORD_HASH),
      P_USU_ACTIVO,
      P_USU_NUMERO_DOCUMENTO,
      TRIM(P_USU_PRIMER_NOMBRE),
      TRIM(P_USU_SEGUNDO_NOMBRE),
      TRIM(P_USU_PRIMER_APELLIDO),
      TRIM(P_USU_SEGUNDO_APELLIDO),
      P_USU_FECHA_DE_NACIMIENTO,
      P_USU_TELEFONO_RESIDENCIA,
      P_USU_TELEFONO_CELULAR,
      P_USU_ZONA,
      TRIM(P_USU_MUNICIPIO),
      TRIM(P_USU_DEPARTAMENTO),
      TRIM(P_USU_CIUDAD),
      TRIM(P_USU_PAIS),
      TRIM(P_USU_CORREO),
      P_USU_NIT,
      SYSTIMESTAMP
    )
    RETURNING USU_Usuario INTO O_USU_USUARIO;

    O_COD_RET := C_OK;
    O_MSG     := 'Usuario registrado correctamente.';

  EXCEPTION
    WHEN DUP_VAL_ON_INDEX THEN
      O_COD_RET := C_ERR;
      IF INSTR(UPPER(SQLERRM), 'UK_MUE_USUARIO_TDC_DOC') > 0 THEN
        O_MSG := 'El número de documento ya está registrado para el tipo de documento seleccionado.';
      ELSIF INSTR(UPPER(SQLERRM), 'UK_MUE_USUARIO_LOGIN') > 0 THEN
        O_MSG := 'El usuario (login) ya está registrado.';
      ELSIF INSTR(UPPER(SQLERRM), 'UK_MUE_USUARIO_NIT') > 0 THEN
        O_MSG := 'El NIT ya está registrado.';
      ELSE
        O_MSG := 'Ya existe un valor único duplicado en usuario.';
      END IF;
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al insertar usuario: ' || SQLERRM;
      O_USU_USUARIO := NULL;
  END PR_USUARIO_INSERTAR;


  PROCEDURE PR_USUARIO_ACTUALIZAR (
    P_USU_USUARIO             IN NUMBER,
    P_ROL_ROL                 IN NUMBER,
    P_TDC_TIPO_DOCUMENTO      IN NUMBER,
    P_PRF_PROFESION           IN NUMBER,
    P_USU_LOGIN               IN VARCHAR2,
    P_USU_NUMERO_DOCUMENTO    IN NUMBER,
    P_USU_PRIMER_NOMBRE       IN VARCHAR2,
    P_USU_SEGUNDO_NOMBRE      IN VARCHAR2,
    P_USU_PRIMER_APELLIDO     IN VARCHAR2,
    P_USU_SEGUNDO_APELLIDO    IN VARCHAR2,
    P_USU_FECHA_DE_NACIMIENTO IN DATE,
    P_USU_TELEFONO_RESIDENCIA IN NUMBER,
    P_USU_TELEFONO_CELULAR    IN NUMBER,
    P_USU_ZONA                IN NUMBER,
    P_USU_MUNICIPIO           IN VARCHAR2,
    P_USU_DEPARTAMENTO        IN VARCHAR2,
    P_USU_CIUDAD              IN VARCHAR2,
    P_USU_PAIS                IN VARCHAR2,
    P_USU_CORREO              IN VARCHAR2,
    P_USU_NIT                 IN NUMBER,
    O_COD_RET                 OUT NUMBER,
    O_MSG                     OUT VARCHAR2
  ) IS
    V_N NUMBER;
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    IF TRIM(P_USU_LOGIN) IS NULL THEN
      O_MSG := 'El login es obligatorio.';
      RETURN;
    END IF;

    IF P_TDC_TIPO_DOCUMENTO IS NULL THEN
      O_MSG := 'El tipo de documento es obligatorio.';
      RETURN;
    END IF;

    IF P_USU_NUMERO_DOCUMENTO IS NULL THEN
      O_MSG := 'El número de documento es obligatorio.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PRIMER_NOMBRE) IS NULL OR TRIM(P_USU_PRIMER_APELLIDO) IS NULL THEN
      O_MSG := 'Nombre y primer apellido son obligatorios.';
      RETURN;
    END IF;

    IF TRIM(P_USU_CORREO) IS NULL THEN
      O_MSG := 'El correo es obligatorio.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PAIS) IS NULL THEN
      O_MSG := 'El país es obligatorio.';
      RETURN;
    END IF;

    IF FN_EXISTE_TIPO_DOC(P_TDC_TIPO_DOCUMENTO) = 0 THEN
      O_MSG := 'El tipo de documento no existe.';
      RETURN;
    END IF;

    IF FN_EXISTE_ROL(P_ROL_ROL) = 0 THEN
      O_MSG := 'El rol indicado no existe.';
      RETURN;
    END IF;

    IF FN_EXISTE_PROF(P_PRF_PROFESION) = 0 THEN
      O_MSG := 'La profesión indicada no existe.';
      RETURN;
    END IF;

    -- Regla PDF: persona jurídica (tipo NIT en catálogo) requiere NIT.
    IF FN_TIPO_DOC_ES_NIT(P_TDC_TIPO_DOCUMENTO) = 1 AND P_USU_NIT IS NULL THEN
      O_MSG := 'Para persona jurídica se debe registrar NIT.';
      RETURN;
    END IF;

    SELECT COUNT(1)
      INTO V_N
      FROM MUE_USUARIO
     WHERE UPPER(TRIM(USU_Login)) = UPPER(TRIM(P_USU_LOGIN))
       AND USU_Usuario <> P_USU_USUARIO;
    IF V_N > 0 THEN
      O_MSG := 'El usuario (login) ya está registrado.';
      RETURN;
    END IF;

    SELECT COUNT(1)
      INTO V_N
      FROM MUE_USUARIO
     WHERE TDC_Tipo_Documento = P_TDC_TIPO_DOCUMENTO
       AND USU_Numero_Documento = P_USU_NUMERO_DOCUMENTO
       AND USU_Usuario <> P_USU_USUARIO;
    IF V_N > 0 THEN
      O_MSG := 'El número de documento ya está registrado para el tipo de documento seleccionado.';
      RETURN;
    END IF;

    SELECT COUNT(1)
      INTO V_N
      FROM MUE_USUARIO
     WHERE UPPER(TRIM(USU_Correo)) = UPPER(TRIM(P_USU_CORREO))
       AND USU_Usuario <> P_USU_USUARIO;
    IF V_N > 0 THEN
      O_MSG := 'El correo electrónico ya está registrado.';
      RETURN;
    END IF;

    IF P_USU_NIT IS NOT NULL THEN
      SELECT COUNT(1)
        INTO V_N
        FROM MUE_USUARIO
       WHERE USU_Nit = P_USU_NIT
         AND USU_Usuario <> P_USU_USUARIO;
      IF V_N > 0 THEN
        O_MSG := 'El NIT ya está registrado.';
        RETURN;
      END IF;
    END IF;

    SELECT COUNT(1) INTO V_N FROM MUE_USUARIO WHERE USU_Usuario = P_USU_USUARIO;
    IF V_N = 0 THEN
      O_COD_RET := C_NOFND;
      O_MSG     := 'Usuario no encontrado.';
      RETURN;
    END IF;

    UPDATE MUE_USUARIO
       SET ROL_Rol                 = P_ROL_ROL,
           TDC_Tipo_Documento      = P_TDC_TIPO_DOCUMENTO,
           PRF_Profesion           = P_PRF_PROFESION,
           USU_Login               = TRIM(P_USU_LOGIN),
           USU_Numero_Documento    = P_USU_NUMERO_DOCUMENTO,
           USU_Primer_Nombre       = TRIM(P_USU_PRIMER_NOMBRE),
           USU_Segundo_Nombre      = TRIM(P_USU_SEGUNDO_NOMBRE),
           USU_Primer_Apellido     = TRIM(P_USU_PRIMER_APELLIDO),
           USU_Segundo_Apellido    = TRIM(P_USU_SEGUNDO_APELLIDO),
           USU_Fecha_De_Nacimiento = P_USU_FECHA_DE_NACIMIENTO,
           USU_Telefono_Residencia = P_USU_TELEFONO_RESIDENCIA,
           USU_Telefono_Celular    = P_USU_TELEFONO_CELULAR,
           USU_Zona                = P_USU_ZONA,
           USU_Municipio           = TRIM(P_USU_MUNICIPIO),
           USU_Departamento        = TRIM(P_USU_DEPARTAMENTO),
           USU_Ciudad              = TRIM(P_USU_CIUDAD),
           USU_Pais                = TRIM(P_USU_PAIS),
           USU_Correo              = TRIM(P_USU_CORREO),
           USU_Nit                 = P_USU_NIT,
           USU_Updated_At          = SYSTIMESTAMP
     WHERE USU_Usuario = P_USU_USUARIO;

    O_COD_RET := C_OK;
    O_MSG     := 'Usuario actualizado correctamente.';

  EXCEPTION
    WHEN DUP_VAL_ON_INDEX THEN
      O_COD_RET := C_ERR;
      IF INSTR(UPPER(SQLERRM), 'UK_MUE_USUARIO_TDC_DOC') > 0 THEN
        O_MSG := 'El número de documento ya está registrado para el tipo de documento seleccionado.';
      ELSIF INSTR(UPPER(SQLERRM), 'UK_MUE_USUARIO_LOGIN') > 0 THEN
        O_MSG := 'El usuario (login) ya está registrado.';
      ELSIF INSTR(UPPER(SQLERRM), 'UK_MUE_USUARIO_NIT') > 0 THEN
        O_MSG := 'El NIT ya está registrado.';
      ELSE
        O_MSG := 'Ya existe un valor único duplicado en usuario.';
      END IF;
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al actualizar usuario: ' || SQLERRM;
  END PR_USUARIO_ACTUALIZAR;


  PROCEDURE PR_USUARIO_CAMBIAR_ESTADO (
    P_USU_USUARIO IN NUMBER,
    P_USU_ACTIVO  IN NUMBER,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  ) IS
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    IF P_USU_ACTIVO IS NULL OR P_USU_ACTIVO NOT IN (0, 1) THEN
      O_MSG := 'El estado activo debe ser 0 o 1.';
      RETURN;
    END IF;

    UPDATE MUE_USUARIO
       SET USU_Activo     = P_USU_ACTIVO,
           USU_Updated_At = SYSTIMESTAMP
     WHERE USU_Usuario = P_USU_USUARIO;

    IF SQL%ROWCOUNT = 0 THEN
      O_COD_RET := C_NOFND;
      O_MSG     := 'Usuario no encontrado.';
      RETURN;
    END IF;

    O_COD_RET := C_OK;
    O_MSG     := 'Estado de usuario actualizado.';

  EXCEPTION
    WHEN DUP_VAL_ON_INDEX THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'El correo ingresado ya existe.';
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al cambiar estado: ' || SQLERRM;
  END PR_USUARIO_CAMBIAR_ESTADO;


  PROCEDURE PR_USUARIO_LOGIN (
    P_USU_LOGIN          IN VARCHAR2,
    P_USU_PASSWORD_HASH  IN VARCHAR2,
    O_CURSOR             OUT SYS_REFCURSOR,
    O_COD_RET            OUT NUMBER,
    O_MSG                OUT VARCHAR2
  ) IS
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF TRIM(P_USU_LOGIN) IS NULL OR TRIM(P_USU_PASSWORD_HASH) IS NULL THEN
      O_MSG := 'Login y contraseña son obligatorios.';
      RETURN;
    END IF;

    OPEN O_CURSOR FOR
      SELECT U.USU_Usuario,
             U.USU_Login,
             U.ROL_Rol,
             U.USU_Primer_Nombre,
             U.USU_Primer_Apellido,
             U.USU_Correo,
             U.USU_TIPO_USUARIO
        FROM MUE_USUARIO U
       WHERE U.USU_Login = TRIM(P_USU_LOGIN)
         AND U.USU_Password_Hash = TRIM(P_USU_PASSWORD_HASH)
         AND U.USU_Activo = 1;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';

  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error en login: ' || SQLERRM;
  END PR_USUARIO_LOGIN;


  PROCEDURE PR_USUARIO_PERFIL_ACTUALIZAR (
    P_USU_USUARIO             IN NUMBER,
    P_USU_PRIMER_NOMBRE       IN VARCHAR2,
    P_USU_SEGUNDO_NOMBRE      IN VARCHAR2,
    P_USU_PRIMER_APELLIDO     IN VARCHAR2,
    P_USU_SEGUNDO_APELLIDO    IN VARCHAR2,
    P_USU_CORREO              IN VARCHAR2,
    P_USU_TELEFONO_RESIDENCIA IN NUMBER,
    P_USU_TELEFONO_CELULAR    IN NUMBER,
    P_USU_ZONA                IN NUMBER,
    P_USU_MUNICIPIO           IN VARCHAR2,
    P_USU_DEPARTAMENTO        IN VARCHAR2,
    P_USU_CIUDAD              IN VARCHAR2,
    P_USU_PAIS                IN VARCHAR2,
    O_COD_RET                 OUT NUMBER,
    O_MSG                     OUT VARCHAR2
  ) IS
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PRIMER_NOMBRE) IS NULL OR TRIM(P_USU_PRIMER_APELLIDO) IS NULL THEN
      O_MSG := 'Nombre y primer apellido son obligatorios.';
      RETURN;
    END IF;

    IF TRIM(P_USU_PAIS) IS NULL THEN
      O_MSG := 'El país es obligatorio.';
      RETURN;
    END IF;

    UPDATE MUE_USUARIO
       SET USU_Primer_Nombre       = TRIM(P_USU_PRIMER_NOMBRE),
           USU_Segundo_Nombre      = TRIM(P_USU_SEGUNDO_NOMBRE),
           USU_Primer_Apellido     = TRIM(P_USU_PRIMER_APELLIDO),
           USU_Segundo_Apellido    = TRIM(P_USU_SEGUNDO_APELLIDO),
           USU_Correo              = TRIM(P_USU_CORREO),
           USU_Telefono_Residencia = P_USU_TELEFONO_RESIDENCIA,
           USU_Telefono_Celular    = P_USU_TELEFONO_CELULAR,
           USU_Zona                = P_USU_ZONA,
           USU_Municipio           = TRIM(P_USU_MUNICIPIO),
           USU_Departamento        = TRIM(P_USU_DEPARTAMENTO),
           USU_Ciudad              = TRIM(P_USU_CIUDAD),
           USU_Pais                = TRIM(P_USU_PAIS),
           USU_Updated_At          = SYSTIMESTAMP
     WHERE USU_Usuario = P_USU_USUARIO;

    IF SQL%ROWCOUNT = 0 THEN
      O_COD_RET := C_NOFND;
      O_MSG     := 'Usuario no encontrado.';
      RETURN;
    END IF;

    O_COD_RET := C_OK;
    O_MSG     := 'Perfil actualizado correctamente.';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al actualizar perfil: ' || SQLERRM;
  END PR_USUARIO_PERFIL_ACTUALIZAR;


  PROCEDURE PR_USUARIO_CAMBIAR_PASSWORD (
    P_USU_USUARIO       IN NUMBER,
    P_PASSWORD_ACTUAL   IN VARCHAR2,
    P_PASSWORD_NUEVO    IN VARCHAR2,
    O_COD_RET           OUT NUMBER,
    O_MSG               OUT VARCHAR2
  ) IS
    V_STORED_PASSWORD MUE_USUARIO.USU_PASSWORD_HASH%TYPE;
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    IF TRIM(P_PASSWORD_ACTUAL) IS NULL OR TRIM(P_PASSWORD_NUEVO) IS NULL THEN
      O_MSG := 'La contraseña actual y la nueva son obligatorias.';
      RETURN;
    END IF;

    SELECT USU_PASSWORD_HASH
      INTO V_STORED_PASSWORD
      FROM MUE_USUARIO
     WHERE USU_Usuario = P_USU_USUARIO;

    IF V_STORED_PASSWORD <> TRIM(P_PASSWORD_ACTUAL) THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'La contraseña actual no coincide.';
      RETURN;
    END IF;

    UPDATE MUE_USUARIO
       SET USU_PASSWORD_HASH = TRIM(P_PASSWORD_NUEVO),
           USU_Updated_At    = SYSTIMESTAMP
     WHERE USU_Usuario = P_USU_USUARIO;

    O_COD_RET := C_OK;
    O_MSG     := 'Contraseña actualizada correctamente.';
  EXCEPTION
    WHEN NO_DATA_FOUND THEN
      O_COD_RET := C_NOFND;
      O_MSG     := 'Usuario no encontrado.';
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al cambiar contraseña: ' || SQLERRM;
  END PR_USUARIO_CAMBIAR_PASSWORD;


  PROCEDURE PR_USUARIO_OBTENER (
    P_USU_USUARIO IN NUMBER,
    O_CURSOR      OUT SYS_REFCURSOR,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  ) IS
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    OPEN O_CURSOR FOR
      SELECT U.USU_Usuario,
             U.ROL_Rol,
             U.TDC_Tipo_Documento,
             U.PRF_Profesion,
             U.USU_Login,
             U.USU_Activo,
             U.USU_Numero_Documento,
             U.USU_Nit,
             U.USU_Primer_Nombre,
             U.USU_Segundo_Nombre,
             U.USU_Primer_Apellido,
             U.USU_Segundo_Apellido,
             U.USU_Fecha_De_Nacimiento,
             U.USU_Telefono_Residencia,
             U.USU_Telefono_Celular,
             U.USU_Zona,
             U.USU_Municipio,
             U.USU_Departamento,
             U.USU_Ciudad,
             U.USU_Pais,
             U.USU_Correo,
             U.USU_TIPO_USUARIO
        FROM MUE_USUARIO U
       WHERE U.USU_Usuario = P_USU_USUARIO
         AND U.USU_TIPO_USUARIO = C_TIPO_CLIENTE;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';

  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al consultar usuario: ' || SQLERRM;
  END PR_USUARIO_OBTENER;


  PROCEDURE PR_USUARIO_MI_PERFIL_OBTENER (
    P_USU_USUARIO IN NUMBER,
    O_CURSOR      OUT SYS_REFCURSOR,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  ) IS
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    OPEN O_CURSOR FOR
      SELECT U.USU_Usuario,
             U.ROL_Rol,
             U.TDC_Tipo_Documento,
             U.PRF_Profesion,
             U.USU_Login,
             U.USU_Activo,
             U.USU_Numero_Documento,
             U.USU_Nit,
             U.USU_Primer_Nombre,
             U.USU_Segundo_Nombre,
             U.USU_Primer_Apellido,
             U.USU_Segundo_Apellido,
             U.USU_Fecha_De_Nacimiento,
             U.USU_Telefono_Residencia,
             U.USU_Telefono_Celular,
             U.USU_Zona,
             U.USU_Municipio,
             U.USU_Departamento,
             U.USU_Ciudad,
             U.USU_Pais,
             U.USU_Correo,
             U.USU_TIPO_USUARIO
        FROM MUE_USUARIO U
       WHERE U.USU_Usuario = P_USU_USUARIO;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';

  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al consultar usuario: ' || SQLERRM;
  END PR_USUARIO_MI_PERFIL_OBTENER;


  PROCEDURE PR_USUARIO_LISTAR (
    P_DOCUMENTO_TEXTO IN VARCHAR2 DEFAULT NULL,
    P_NOMBRE          IN VARCHAR2 DEFAULT NULL,
    P_EMAIL           IN VARCHAR2 DEFAULT NULL,
    O_CURSOR          OUT SYS_REFCURSOR,
    O_COD_RET         OUT NUMBER,
    O_MSG             OUT VARCHAR2
  ) IS
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    OPEN O_CURSOR FOR
      SELECT U.USU_Usuario,
             U.ROL_Rol,
             U.USU_Login,
             U.USU_Numero_Documento,
             U.USU_Primer_Nombre,
             U.USU_Primer_Apellido,
             U.USU_Pais,
             U.USU_Correo,
             U.USU_TIPO_USUARIO
        FROM MUE_USUARIO U
       WHERE U.USU_TIPO_USUARIO = C_TIPO_CLIENTE
         AND (P_DOCUMENTO_TEXTO IS NULL OR LENGTH(TRIM(P_DOCUMENTO_TEXTO)) = 0
              OR INSTR(TO_CHAR(U.USU_Numero_Documento), TRIM(P_DOCUMENTO_TEXTO)) > 0)
         AND (P_NOMBRE IS NULL OR LENGTH(TRIM(P_NOMBRE)) = 0
              OR UPPER(U.USU_Primer_Nombre || ' ' || U.USU_Primer_Apellido) LIKE '%' || UPPER(TRIM(P_NOMBRE)) || '%')
         AND (P_EMAIL IS NULL OR LENGTH(TRIM(P_EMAIL)) = 0
              OR UPPER(U.USU_Correo) LIKE '%' || UPPER(TRIM(P_EMAIL)) || '%')
       ORDER BY U.USU_Usuario DESC;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';

  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al listar usuarios: ' || SQLERRM;
  END PR_USUARIO_LISTAR;


  PROCEDURE PR_USUARIO_ELIMINAR (
    P_USU_USUARIO IN NUMBER,
    O_COD_RET     OUT NUMBER,
    O_MSG         OUT VARCHAR2
  ) IS
    V_COMPRAS NUMBER;
  BEGIN
    O_COD_RET := C_ERR;
    O_MSG     := NULL;

    IF P_USU_USUARIO IS NULL THEN
      O_MSG := 'Identificador de usuario inválido.';
      RETURN;
    END IF;

    SELECT COUNT(*)
      INTO V_COMPRAS
      FROM MUE_ORDEN_VENTA
     WHERE USU_Usuario = P_USU_USUARIO;

    IF V_COMPRAS > 0 THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'No se puede eliminar: el cliente ya tiene compras registradas.';
      RETURN;
    END IF;

    DELETE FROM MUE_USUARIO
     WHERE USU_Usuario = P_USU_USUARIO
       AND USU_TIPO_USUARIO = C_TIPO_CLIENTE;

    IF SQL%ROWCOUNT = 0 THEN
      O_COD_RET := C_NOFND;
      O_MSG     := 'Usuario no encontrado.';
      RETURN;
    END IF;

    O_COD_RET := C_OK;
    O_MSG     := 'Usuario eliminado correctamente.';

  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al eliminar usuario: ' || SQLERRM;
  END PR_USUARIO_ELIMINAR;


  PROCEDURE PR_PROFESION_LISTAR (
    O_CURSOR  OUT SYS_REFCURSOR,
    O_COD_RET OUT NUMBER,
    O_MSG     OUT VARCHAR2
  ) IS
  BEGIN
    OPEN O_CURSOR FOR
      SELECT PRF_Profesion, PRF_Nombre
        FROM MUE_PROFESION
       ORDER BY PRF_Nombre;

    O_COD_RET := C_OK;
    O_MSG     := 'OK';
  EXCEPTION
    WHEN OTHERS THEN
      O_COD_RET := C_ERR;
      O_MSG     := 'Error al listar profesiones: ' || SQLERRM;
  END PR_PROFESION_LISTAR;

END PKG_MUE_USUARIO;
/
