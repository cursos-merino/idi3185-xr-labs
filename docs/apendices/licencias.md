# Licencias y cuentas

## Qué necesitas para comenzar

Puedes realizar M0, M1 y los bloques VR y AR con Unity Personal.
Solicita Unity Student en la **semana 1** para preparar el bloque MR.
No necesitas comprar una licencia Pro para comenzar ni tener un Mac propio
para cursar el bloque: el ayudante coordinará los builds en el Mac del curso.

!!! warning "Vision Pro: comprobación práctica pendiente"
    El soporte de Unity incluye visionOS en los planes Student y Educator,
    y excluye Education Grant. La ejecución del modo **RealityKit with
    PolySpatial** en un volumen se está verificando antes de publicar esa ruta.
    No confundas una ventana 2D con una experiencia espacial PolySpatial.

Consulta el [alcance de las licencias educativas para visionOS](https://support.unity.com/hc/en-us/articles/28125643975444-Can-I-use-my-education-license-to-develop-for-VisionOS).

## Solicitar Unity Student

1. Abre [Unity Student](https://unity.com/products/unity-student) e inicia
   la solicitud para educación superior (**Post-Secondary**).
2. Inicia sesión con tu Unity ID. Conserva esa misma cuenta para el curso.
3. Completa la verificación de SheerID con los antecedentes académicos solicitados.
4. Revisa el correo con el resultado y canjea el beneficio siguiendo sus instrucciones.

La verificación suele ser inmediata; si exige documentos, revisa el correo.
Si supera cinco días hábiles, contacta al soporte de SheerID y avisa al ayudante.

### Alternativa de vinculación con GitHub

Existe un [flujo de Unity para cuentas de GitHub Student](https://id.unity.com/en/notGithubStudent).
Si Unity ofrece esa opción, autoriza tu cuenta, solicita el Student Developer
Pack si aún no lo tienes y vuelve a Unity para canjear el beneficio al aprobarse.
La aprobación de GitHub puede tardar semanas. No dependas de que Unity aparezca
entre los beneficios del Pack; si la opción no está disponible, usa SheerID.
Tener GitHub Student no demuestra que Unity Student esté activo.

## Activar y verificar en Unity Hub

1. Abre Unity Hub e inicia sesión con el Unity ID usado en la solicitud.
2. Ve a **Settings/Preferences → Licenses**. Los nombres pueden variar según
   la versión del Hub.
3. En **Add license**, sigue el método indicado en el correo de aprobación;
   si recibiste una clave, usa la activación por número de serie.
4. Pulsa **Refresh** y comprueba el tipo de licencia y su vigencia.
5. Si solo aparece Personal, revisa la cuenta y el canje antes de continuar.

Guía oficial: [gestionar licencias en Unity Hub](https://docs.unity.com/en-us/hub/manage-license).

## Vigencia y problemas de verificación

Unity Student dura un año, está asociado a un único Unity ID y requiere
renovación; no se renueva automáticamente. Puedes solicitarla desde 60 días
antes del vencimiento si sigues cumpliendo los requisitos.

Si falla el trámite, avisa al ayudante sin publicar documentos académicos ni
claves de licencia en Issues. Mientras se resuelve, avanza con Personal en
M0, M1, VR y AR; coordina MR con el equipo docente. No compartas cuentas.

## Apple Account gratuito para quien use Mac propio

Para probar apps personales con Xcode puedes usar tu Apple Account (antes
Apple ID) como **Personal Team**, sin pagar el Apple Developer Program.

1. En Xcode, añade tu cuenta en **Settings → Accounts** y acepta los acuerdos
   que se soliciten.
2. Abre el proyecto generado por Unity y selecciona el target de la app.
3. En **Signing & Capabilities**, activa **Automatically manage signing**,
   selecciona tu **Personal Team** y usa un Bundle Identifier propio.
4. Prepara el dispositivo y ejecuta la app según las instrucciones del módulo.

La firma gratuita tiene límites: los perfiles vencen a los **7 días** y deberás
volver a compilar e instalar. No todas las capacidades están disponibles.
Es una ruta de pruebas personales, distinta de la instalación del laboratorio.

Fuentes: [Personal Team y límites](https://developer.apple.com/help/account/basics/about-your-developer-account/)
y [asignar un equipo de firma en Xcode](https://help.apple.com/xcode/mac/current/en.lproj/dev23aab79b4.html).
