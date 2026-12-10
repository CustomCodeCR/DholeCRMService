## [1.49.1] - 2026-12-10

- Corrige edición geográfica de ubicaciones de prospectos sin exigir coordenadas; conserva compatibilidad REST y realtime.

## [1.49.0] - 2026-12-10

- Filtros de fecha de creación y ubicación; búsqueda de direcciones en cuentas y prospectos.
- Actualiza Microsoft.Bcl.Cryptography a 10.0.16 para resolver GHSA-jhxf-6qff-p2jg.

## [1.47.3] - 2026-12-01

- Selectively backport hosted exact-image builds, verified artifact download with retry before database changes, host lease and dedicated production runner. Preserve master business baseline, migration and readiness gates.

## [1.43.1] - 2026-11-23 · DH-20261123-CRM-LEAD-AUDIT-431

- PATCH: historial persistente por prospecto con antes/después, actor Auth, fecha y paginación. Captura altas, ediciones, asignaciones, conversiones, archivos y ubicaciones en la transacción de PostgreSQL del evento.
- GET /api/crm/leads/{id}/change-history respeta los permisos de prospecto y su propietario. Migración con fecha real de creación para prospectos anteriores, sin inventar revisiones históricas; preserva Outbox/Inbox y REST.
- Coordinado con DholeWeb 1.120.10. CRM 1.43.0 → 1.43.1, versión global 1.120.10. CI y staging pendientes; producción no autorizada.

## [1.43.0] - 2026-11-22 · DH-20261122-OPS-CASE-OVERVIEW-414

- MINOR: consulta `GET /api/crm/accounts/labels?ids=...` para resolver nombres de cuentas en lotes (hasta 100 IDs) desde Operaciones; consulta con `CrmAccess.VisibleAccounts` y `crm.account.read`, sin filtrar cuentas ocultas.
- Respuesta mínima `id`, `displayName`, `legalName`; no expone documentos, contactos, datos comerciales ni modifica registros CRM.
- DholeCRMService 1.42.8 → 1.43.0, ecosistema 1.118.0 → 1.119.0. CI y staging pendientes; producción no autorizada.


## [1.42.8] - 2026-11-20 (DH-20261120-PRICING-CRM-PREFERRED-324 · beneficios preferenciales conectados a Pricing)

- PATCH: habilita estado CONNECTED de acuerdos de CRM visibles para Pricing; preserva autorización, resolver existente y contratos REST; sin migraciones.
- Coordinado con Web/System 1.104.5; CI y staging pendientes.

## [1.42.7] - 2026-11-20 (DH-20261120-CRM-INVITEE-VISIBILITY-323 · promoción selectiva a master)

- PATCH: muestra nombres reales de invitados internos en actividades mediante consulta restringida a Auth; preserva los registros de participantes ante fallos del directorio.
- Agenda compartida autoriza lectura de actividades propias o invitadas a usuarios internos con permisos de tareas/seguimientos; sin ampliar acceso a otras cuentas ni cambiar los contratos REST o SignalR existentes.
- Promoción selectiva desde develop: DholeCRMService 1.42.6 → 1.42.7, ecosistema y Web hasta 1.104.3. Los demás componentes no se modifican. CI, staging y smoke tests obligatorios antes de producción.

## [1.42.6] - 2026-11-20 (DH-20261120-CRM-INVITEE-SYNC-309 · promoción de persistencia de invitados CRM)

- PATCH: corrige la propagación de invitados añadidos a actividades hacia compromisos pendientes ya existentes, guardados atómicamente y con notificaciones durables idempotentes.
- La agenda Web conserva invitados seleccionados fuera de la primera página de Auth y verifica por GET la persistencia antes de confirmar actualizaciones; mantiene compatibilidad REST y SignalR.
- Coordinación global Web/System 1.42.4 → 1.103.21, CRM 1.42.5 → 1.42.6; no se arrastran cambios de módulos no relacionados. CI y staging obligatorios; producción autorizada mediante solicitud expresa de promoción a master.

## [1.42.4] - 2026-11-20 (DH-20261120-CRM-AGREEMENT-INVITEES-295 · invitados en acuerdos derivados)

- PATCH: los compromisos derivados de actividades heredan y persisten invitados internos, invitaciones y recordatorios por outbox; se cubren creación, notas y edición.
- Migración aditiva reconstruye relaciones faltantes en compromisos abiertos sin revertir invitados retirados voluntariamente. Los formularios consultan Auth para validar permisos efectivos.
- Pruebas de persistencia real, idempotencia y no generar avisos retroactivos. CRM 1.42.3 → 1.42.4; ecosistema 1.103.17. Release independiente de cambios recientes de tarifas.
- CI/staging previos a master, producción no autorizada.

## [1.42.3] - 2026-11-19 (DH-20261119-CRM-TIERED-CHECK-293 · habilitar TIERED_SALE en PostgreSQL)

- PATCH: corrige la restricción ck_crm_preferential_rate_type que solo admitía seis tipos; añade TIERED_SALE, previamente admitido por el dominio y persistido en tier_sales_json.
- Migración EF Core aditiva no destructiva; PostgreSQL deja guardar ventas preferenciales por tramos para cargos existentes, conservando los registros previamente creados.
- Prueba de integración del CHECK en PostgreSQL; migrador de staging/producción aplica la migración antes de reiniciar API. Compatible con REST, CQRS, SignalR y outbox/inbox.
- Coordinado con DholeWeb/DholeSystem 1.103.16; pasar CI y staging antes del release master.

## [1.42.2] - 2026-11-19 (DH-20261119-CRM-INVITATIONS-SAVE-290 · guardado de actividades CRM con invitados)

- PATCH: valida invitados internos con el directorio activo y autorizado de Auth compartido con el selector de agenda, evitando la consulta individual de permisos por invitado.
- Persistencia de memberships estables con invitaciones y avisos individuales por outbox, manteniendo REST, SignalR e idempotencia.
- Pruebas de dos invitados, usuario no autorizado, usuarios paginados y lista vacía; fallas de Auth controladas con 503.
- DholeCRMService 1.42.1 → 1.42.2, ecosistema Web/System 1.103.11. Producción pendiente de autorización y staging.

## [1.42.1] - 2026-11-19 (DH-20261119-CRM-FOLLOWUP-EDIT-PROMOTION-286 · edición completa de seguimientos)

- PATCH: promueve desde staging el endpoint PUT /api/crm/followups/{id}/details. Actualiza asunto, fechas, responsable, invitados y estrategias de notificación sin duplicar la tarea, con control de versión e historial de cambios.
- Reprograma avisos durables del responsable e invitados vía outbox; versiones antiguas del recordatorio quedan invalidadas. Conserva contratos REST y realtime.
- DholeCRMService 1.42.0 → 1.42.1, ecosistema Dhole 1.103.9 → 1.103.10. Coordinado con DholeSystem y DholeWeb; staging previamente validado.

## [1.42.0] - 2026-11-19 (DH-20261119-PRICING-CLIENT-COUNTRY-PROD-271 · Promoción de clasificación Incoterm por país del cliente)

- MINOR: libera de forma coordinada el campo aditivo countryId de cuentas y prospectos en /api/crm/pricing-client-options, preservando permisos y filtros.
- En master se incorpora el cambio previamente validado en develop. Web y System avanzan 1.100.0 → 1.101.0; CRM 1.41.0 → 1.42.0. Sin migraciones ni modificación de eventos realtime.
- Release de staging seguido de promoción de master con autorización del usuario.

## [1.41.0] - 2026-11-19 (DH-20261119-CRM-PREFERENTIAL-MATCH-270 · backport a master de tarifas por servicio)

- MINOR: portado de develop el nuevo ServiceCodes de CRM, migración PostgreSQL aditiva y resolvedor REST por coincidencia más específica.
- Se permiten reglas generales y combinaciones más específicas simultáneamente, con selección por cantidad de condiciones y fallback.
- Conserva las versiones de componentes no modificados y evita importar otros releases de develop pendientes en master.
- CRM 1.39.0 → 1.41.0; ecosistema Web/System 1.98.0 → 1.100.0. CI/staging requeridos; sin despliegue de producción manual autorizado.

## [1.39.0] - 2026-11-19 (DH-20261119-CRM-PREFERENTIAL-SCOPE-267 · alcance preferencial por naviera e Incoterm)

- MINOR: backport desde develop de acuerdos preferenciales condicionados por naviera e Incoterm, con migración PostgreSQL aditiva y validación de conflictos.
- Preserva los acuerdos sin ámbito específico y no modifica los costos de Pricing.
- DholeCRMService 1.38.0 → 1.39.0; ecosistema Web/System 1.97.9 → 1.98.0; conservar correcciones CIF ya incluidas en master.
- Promoción coordinada a master luego de CI y verificación staging; no autorizar despliegue de producción automáticamente.

## [1.38.0] - 2026-11-18

### Added
- Prospect capture notes, acquisition detail, linked contacts, geo locations and conversion to accounts.
- Scope-protected prospect contact endpoints and transactional retention of contact identity on conversion.
- Durable CRM realtime invalidations and backwards-compatible REST contracts.

## [1.37.0] - 2026-11-18 (CRM: agenda compartida e invitados internos)

- MINOR DH-20261118-CRM-SHARED-AGENDA-229: invitados internos a actividades y seguimientos, modelo de asociaciones individuales, migración PostgreSQL aditiva, consulta de invitados, lectura de agenda compartida y registro de cambios.
- Recordatorios Email/System por destinatario con claves idempotentes en Outbox y prevención de avisos posteriores a una desinvitación. Las actividades recurrentes heredan invitados. REST compatible.
- DholeCRMService 1.36.0 → 1.37.0; DholeWeb 1.82.0 → 1.83.0; ecosistema 1.86.0 → 1.87.0. CI/staging pendientes; no producción.

## [1.36.0] - 2026-11-17 (Contactos operativos de clientes)

- MINOR DH-20261117-CRM-OPS-CONTACTS-204: nueva bandera por vínculo cuenta-contacto para encargados de operaciones, independiente de un único contacto principal por cuenta. Consulta restringida de responsables activos por cliente para expedientes.
- Migración PostgreSQL aditiva, índice único de contacto principal activo; cambios de bandera publican invalidación realtime transaccional mediante outbox cuando está habilitado el lote universal. Compatibilidad REST conservada.
- CRM 1.35.0 → 1.36.0; ecosistema 1.73.0 → 1.74.0. Pendientes CI, staging y revisión de duplicados históricos antes de master.

## [1.35.0] - 2026-11-17 (CRM: consulta fiscal segura mediante POST)

- MINOR DH-20261117-HACIENDA-POST-197: agrega POST /api/crm/hacienda/lookup con JSON autenticado y los mismos scopes, cache, validación de país, límites de concurrencia y respuesta que el GET anterior. Evita exponer identificaciones en URLs y previene rechazos del proxy vinculados a parámetros fiscales.
- GET permanece para compatibilidad; no modifica datos, Outbox, SignalR, tablas ni APIs existentes. CRM 1.34.2 → 1.35.0; ecosistema 1.70.6 → 1.71.0. CI y prueba real en staging pendientes; producción no autorizada.


## [1.34.2] - 2026-11-17 (CRM: concurrencia Hacienda y recuperación ante saturación)

- PATCH DH-20261117-CRM-HACIENDA-NETWORK-192: evita el cuello de botella de una única consulta Hacienda para todos los contribuyentes. Permite hasta cuatro consultas salientes concurrentes y limita la espera en cola a cuatro segundos, respondiendo 503 controlado ante saturación en vez de agotar el timeout del Gateway.
- Conserva cache de 12 horas, validación del país y del JWT/scope, contrato REST, mensajes sin datos fiscales en errores, Outbox/SignalR y guardado manual. En Web se reintenta una sola falla de transporte, sin repetir respuestas HTTP.
- DholeCRMService 1.33.1 → 1.34.2; Web 1.67.0 → 1.67.1; ecosistema 1.70.1 → 1.70.2. CI y staging antes de master y producción.

## [1.33.1] - 2026-11-16 (Completar actividades con hora del servidor)

- PATCH DH-20261116-CRM-ACTIVITY-COMPLETE-175: POST /api/crm/activities/{id}/complete acepta occurredAt opcional y registra la hora UTC del servidor cuando viene sin fecha; sigue rechazando instantes futuros o sin UTC. Normaliza el alias heredado Completed a COMPLETED sin saltarse la verificación del resultado activo en Config y devuelve errores diferenciados.
- Pruebas unitarias de timestamp ausente, pasado, futuro, Kind local y normalización de resultados. CRM 1.32.0 → 1.33.1, Web 1.62.7 → 1.62.8, DholeSystem/ecosistema 1.63.9 → 1.63.10. Compatibilidad REST, ACL, Outbox y SignalR conservadas; CI y staging requeridos antes de producción.

## [1.32.0] - 2026-11-14

- MINOR DH-20261114-CRM-CALENDAR-SPANS-142: el calendario CRM muestra barras continuas entre días y bloques de duración real entre horas, y los seguimientos comerciales admiten fecha/hora de inicio y finalización. Los recordatorios mantienen su disparador de vencimiento, permisos y compatibilidad con los registros anteriores.
- Incremento coordinado desde Web 1.53.0 → 1.54.0, CRM 1.31.0 → 1.32.0 y DholeSystem/ecosistema 1.53.0 → 1.54.0. Migración aditiva StartAt; validación CI y staging antes de master.

## [1.31.0] - 2026-11-13

- MINOR DH-20261113-CRM-BITACORA-DIRECT-TASKS-PARENT-141: vínculo explícito `OriginActivityId` desde recordatorios hacia bitácoras; backport de migración de FK a master y compatibilidad de lectura del historial anterior con sufijo «(tarea de bitácora)». Las tareas nuevas registran el identificador padre, y las anteriores siguen apareciendo en compromisos y detalle.
- El endpoint parent-activity distingue bitácoras completadas, mantiene ACL del cliente y permite lectura autorizada de bitácoras. Los avisos de tareas usan 60 minutos por defecto, Outbox/realtime y REST existente. CRM 1.30.0 → 1.31.0, Web 1.51.2 → 1.52.0, ecosistema 1.51.2 → 1.52.0. Validación CI y staging requerida.

## [1.30.0] - 2026-11-13

- MINOR DH-20261113-CRM-BITACORA-AGREEMENT-TASKS-138: tareas de acuerdos en bitácoras completadas utilizan los Followups existentes con recordatorio anticipado de 60 minutos por defecto y trazabilidad de origen en el historial, sin programar recordatorios para la gestión ya realizada. También aplica a tareas incorporadas posteriormente desde la edición de bitácoras.
- CRM 1.29.0 → 1.30.0; Web 1.50.0 → 1.51.0; sistema/ecosistema 1.50.0 → 1.51.0. Sin migración, contratos compatibles, Outbox/SignalR sin cambio; CI y staging pendientes.

## [1.29.0] - 2026-11-13

- MINOR DH-20261113-CRM-SELLER-ACTIVITY-REPORTS-137: GET /api/crm/activities/report para informes generales y por vendedor, filtrados por período, responsable, tipo, estado y origen. Incluye registros sin agenda en Bitácora y recordatorios sin doble contabilización, manteniendo ACL por cuenta/prospecto y propietario.
- Endpoint REST de solo lectura, sin migraciones ni nuevos eventos; compatible con SignalR/Outbox existentes. CRM 1.28.4 → 1.29.0, Web 1.49.0 → 1.50.0 y ecosistema 1.49.0 → 1.50.0. CI/staging pendientes; producción no autorizada.

## [1.28.4] - 2026-11-13

- PATCH DH-20261113-CRM-AGENDA-NOTES-FILTERS-136: servicio CRM coordinado con vistas Agenda y Bitácora/Notas de DholeWeb 1.49.0. Mantiene sin cambios los endpoints de actividades/bitacora, ACL por vendedor, filtros por cliente/prospecto y documentos; sin modificaciones a contratos REST, SignalR ni Outbox.
- CRM 1.28.3 → 1.28.4, Web 1.48.4 → 1.49.0, DholeSystem/ecosistema 1.48.4 → 1.49.0; no autorizado despliegue productivo de este release.

## [1.28.3] - 2026-11-13

- PATCH DH-20261113-PRODUCTION-DEPLOY-SKIP-135: elimina exclusiones de commits [no-prod] que dejan el despliegue de CRM en Skipped. Push a master ejecuta compilación, migraciones, despliegue y health checks. Sin cambios funcionales REST/SignalR ni modelo de datos.
- Auth 1.9.2 → 1.9.3, CRM 1.28.2 → 1.28.3, Web 1.48.3 → 1.48.4 y ecosistema 1.48.3 → 1.48.4. CI y staging antes de producción; publicación solicitada el 2026-11-13.

## [1.28.2] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-ACL-134: release coordinado que consolida verificación de visibilidad de prospectos en el listado y detalle de Bitácora; el endpoint de master ya incorpora el aislamiento de prospectos por vendedor o permiso global de prospectos.
- Mantiene API REST, SignalR, documentos y recordatorios. Auth 1.9.1 → 1.9.2; CRM 1.28.1 → 1.28.2; Web 1.48.2 → 1.48.3; ecosistema 1.48.2 → 1.48.3. Producción no autorizada.

## [1.28.1] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-FILTER-133: sincronización de versión de Auth/CRM con el ajuste del filtro de tipos de Bitácora de Web; sin cambios adicionales de permisos o contratos. Mantiene REST, realtime y ACL.
- Auth 1.9.0 → 1.9.1; CRM 1.28.0 → 1.28.1; Web 1.48.0 → 1.48.2; global 1.48.2. Producción no autorizada.

## [1.28.0] - 2026-11-13

- MINOR DH-20261113-CRM-COMMERCIAL-LOG-131: `GET /api/crm/activities/bitacora` consulta únicamente gestiones completadas con filtros de fecha/tipo/responsable/cliente/prospecto, conserva ACL, notas, participantes, adjuntos y compatibilidad REST y realtime.
- CRM 1.27.4 → 1.28.0; Web 1.47.4 → 1.48.0; Auth 1.8.1 → 1.9.0; global 1.48.0. Producción no autorizada.

## [1.27.4] - 2026-11-13

- PATCH DH-20261113-CRM-DRAFT-RECOVERY-130: incrementa la versión del componente CRM como parte del release coordinado Web/CRM/System. La protección y recuperación de borradores es local en DholeWeb; no se alteran endpoints, esquema, ACL, SignalR ni Outbox de CRM.
- DholeCRMService 1.27.3 → 1.27.4; DholeWeb 1.47.3 → 1.47.4; ecosistema 1.47.3 → 1.47.4. CI, compilación, pruebas y staging pendientes. Producción no autorizada.

## [1.27.3] - 2026-11-12

- PATCH DH-20261112-CRM-ACTIVITY-PRODUCTION-129: publicación expresamente autorizada de la corrección `DH-20261112-CRM-ACTIVITY-DB-CONSTRAINT-128` validada en CI y staging. Sin cambios funcionales adicionales; se mantienen REST, SignalR, Outbox y registro histórico.
- Web 1.47.2 → 1.47.3; CRM 1.27.2 → 1.27.3; ecosistema 1.47.2 → 1.47.3. La integración sigue el orden develop → staging → master → producción.

## [1.27.2] - 2026-11-12

- PATCH DH-20261112-CRM-ACTIVITY-DB-CONSTRAINT-128: corrige HTTP 409 al guardar «Seguimiento comercial», WhatsApp, Recomendación y Oferta, extendiendo la restricción real `ck_crm_activity_type` de PostgreSQL mediante migración EF Core sin pérdida de actividades.
- La creación distingue una restricción SQL de un registro modificado; mantiene bitácora sin agenda, notas, participantes, documentos, REST y SignalR/Outbox. Pruebas de integración con los nueve tipos permitidos y rechazo de códigos inválidos.
- CRM 1.27.1 → 1.27.2; Web 1.47.1 → 1.47.2; ecosistema 1.47.1 → 1.47.2. CI y staging pendientes, producción no autorizada.

## [1.27.1] - 2026-11-12

- PATCH DH-20261112-CRM-BITACORA-PRODUCTION-127: publicación autorizada a producción de actividades CRM sin agenda y recordatorios explícitos, sin modificaciones de API ni esquema frente al release 126 validado en staging. CRM 1.27.0 → 1.27.1, Web 1.47.0 → 1.47.1, ecosistema 1.47.0 → 1.47.1.
- Staging y CI deberán validarse antes de promover el mismo release a master; producción autorizada expresamente.

## [1.27.0] - 2026-11-12

- MINOR DH-20261112-CRM-BITACORA-REMINDERS-126: registros comerciales sin fechas programadas se guardan como Completed en el instante de creación, nunca como Scheduled sin inicio ni se encolan avisos.
- Conserva registros históricos, actividades futuras y sus recordatorios, permisos, notas, adjuntos, REST y SignalR/Outbox sin migración.
- Prueba para actividades sin agenda; CRM 1.26.0 → 1.27.0, Web 1.46.0 → 1.47.0, ecosistema 1.46.0 → 1.47.0. CI y staging pendientes, producción no autorizada.

## [1.26.0] - 2026-11-12

- MINOR DH-20261112-CRM-ACTIVITY-TYPES-125: actividades CRM admiten Seguimiento comercial, WhatsApp, Recomendación y Oferta; CALL conserva su código y recordatorio de llamada telefónica. Se mantienen las cinco clasificaciones históricas y el recurso FOLLOWUP separado.
- La validación de creación/edición acepta los códigos del catálogo Config; recordatorios genéricos usan el canal realtime/Outbox existente. Pruebas unitarias para códigos válidos y rechazo de desconocidos.
- DholeCRMService 1.25.3 → 1.26.0; DholeConfigService 1.5.0; DholeWeb 1.46.0; ecosistema 1.46.0. CI y staging pendientes; producción no autorizada.

## [1.25.3] - 2026-11-12

- PATCH DH-20261112-CRM-REMINDER-CONTEXT-124: correos de actividades y seguimientos CRM muestran Cliente o Prospecto con nombre actual, incluso cuando la relación viene de la oportunidad comercial; notificaciones de supervisión conservan vendedor, compromiso y vencimiento.
- Añade enlace HTML seguro y directo al detalle `/crm/activities/{id}` o `/crm/followups/{id}`, con URL pública configurable por entorno; las notificaciones internas mantienen texto plano y reciben ruta segura en el payload para navegación existente.
- Pruebas unitarias de nombres y escape HTML, rutas cliente/prospecto, URL de staging y bloqueo de esquemas externos. Sin cambios de esquema, REST, SignalR ni claves de deduplicación/outbox.
- DholeCRMService 1.25.2 → 1.25.3; DholeSystem/ecosistema 1.44.2 → 1.44.3. CI, compilación, pruebas y staging pendientes; no se autoriza despliegue a producción.

## [1.25.2] - 2026-11-12

- PATCH DH-20261112-PRICING-CRM-LEAD-OWNER-120: corregido endpoint GET /pricing-client-options; prospectos usan su IsCastroFallasExecutive real, sin fijarlo en false. Pricing muestra al responsable institucional Castro Fallas aun cuando ExecutiveUserId sea el usuario operativo que creó o custodia el prospecto.
- Se conserva filtrado por scopes y ACL existentes, paginación, búsqueda, API REST y SignalR/Outbox. Se agrega test de regresión del contrato de proyección institucional.
- CRM 1.25.1 → 1.25.2 y DholeSystem/ecosistema 1.43.7 → 1.43.8. DholeWeb 1.43.6 y PricingService 1.16.3 sin cambios. Pendiente validación en staging de TARIFARIO y de borradores de Pricing antes del despliegue a producción.

## [1.25.1] - 2026-11-12

- PATCH DH-20261112-CRM-PRODUCTION-GATE-113: elimina la condición de exclusión en el workflow de producción CRM que causó el estado Skipped del release de agrupación de cuentas.
- Restaura los despliegues automáticos con push a master y conserva workflow_dispatch, migraciones versionadas, health checks, REST y SignalR/Outbox.
- El modelo de agrupación de cuentas permanece intacto; CRM 1.25.0 → 1.25.1, ecosistema 1.41.2, DholeWeb 1.41.1 sin modificaciones. Despliegue CRM autorizado en esta conversación.

## [1.25.0] - 2026-11-12

- MINOR DH-20261112-CRM-ACCOUNT-GROUPS-112: agrupación comercial de cuentas bajo una cuenta principal, manteniendo la identidad fiscal, vendedor, contactos y contratos de cada cuenta.
- Endpoints REST GET /accounts/{id}/group, POST /accounts/{id}/group/members y DELETE /accounts/{id}/group/members/{memberId}, con control de versión, ACL y prevención de jerarquías circulares.
- Consultas compartidas para actividades, seguimientos, análisis comercial, procedimientos específicos, tarifas preferenciales, rutas y oportunidades/cotizaciones CRM. Conserva el productor realtime/outbox existente.
- DholeCRMService 1.24.1 → 1.25.0; DholeWeb → 1.41.0; ecosistema 1.41.0. Validaciones CI y staging pendientes; sin despliegue autorizado a producción.

## [1.24.1] - 2026-11-12

- PATCH DH-20261112-CRM-DRAFT-DHMODAL-111: versión coordinada de CRM con la sustitución del diálogo nativo del autoguardado de DholeWeb por DhModal.
- No modifica endpoints, base de datos, migraciones, permisos ni eventos SignalR. Compatible con Web 1.39.1 y System 1.39.1 en master.

## [1.24.0] - 2026-11-11

- MINOR DH-20261111-CRM-DRAFT-RECOVERY-109: versión coordinada de CRM con el nuevo mecanismo de recuperación de formularios de DholeWeb 1.39.0. Sin cambios a endpoints, modelo de datos o comportamiento de API: los borradores se conservan localmente en Web hasta confirmar la operación CRM por REST, manteniendo los canales realtime actuales.
- DholeCRMService 1.23.0 → 1.24.0; ecosistema 1.39.0. CI y staging pendientes, sin autorización para despliegue en producción.

## [1.23.0] - 2026-11-11

- MINOR DH-20261111-CRM-ACCOUNT-INLINE-RELATIONS-107: permite registrar contactos y direcciones opcionales al crear una cuenta en una sola transacción EF Core. Incluye permisos, validación de país, contactos principales y jerarquías geográficas, sin alterar las APIs REST existentes.
- La creación de cuentas sin contactos ni direcciones conserva su funcionamiento previo. CRM 1.22.0 → 1.23.0; versión global del ecosistema Dhole 1.38.0. CI y staging pendientes; no se autoriza despliegue a producción.

## [1.22.0] - 2026-11-11

- MINOR DH-20261111-CRM-QUOTE-MULTI-CONTACTS-102: configuración por cuenta de todos los destinatarios de cotizaciones futuras. Elimina el selector de QUO y permite elegir varios contactos con DhMultiSelect; se preservan las opciones solo vendedor o cliente con CC vendedor asignado.
- CRM guarda y valida la lista y migra el contacto único anterior; Pricing comprueba todos los contactos antes de preparar el PDF y envía los correos mediante el Outbox idempotente. APIs REST y arquitectura realtime compatibles.
- Versión global Dhole 1.36.0. CI y staging pendientes; no desplegar a producción sin autorización.

## [1.21.0] - 2026-11-11

- MINOR DH-20261111-CRM-VISIT-LOCATIONS-096: nuevo registro seguro de ubicaciones para prospectos, con endpoint de consulta/creación/edición, migración PostgreSQL aditiva y eventos existentes de lista de prospectos por outbox.
- DholeWeb 1.34.0 consulta direcciones de cuentas y prospectos y recupera búsqueda Geoapify con fallback. Ecosistema Dhole 1.34.0; pruebas de staging pendientes.

## [1.20.1] - 2026-11-11

- PATCH DH-20261111-CRM-QUOTE-PREFERENCE-REALTIME-094: la preferencia de destinatarios de cotizaciones por cuenta emite invalidación de CRM mediante Outbox/SignalR existente cuando las flags del release realtime están aprobadas; mantiene REST e idempotencia.
- Completa el release 093 con System/global 1.33.1. CI y staging pendientes.

## [1.20.0] - 2026-11-11

- MINOR DH-20261111-CRM-ACCOUNT-QUOTE-DELIVERY-093: configura por cuenta destinatarios de todas las próximas cotizaciones: vendedor únicamente o contacto del cliente con copia al vendedor asignado.
- La preferencia se guarda en CRM, se valida en Pricing en cada envío y se edita sin seleccionar QUO. REST, SignalR, Outbox y el procesamiento idempotente se mantienen.
- Versión global Dhole 1.33.0. CI y staging pendientes; producción no autorizada hasta validación.

## [1.19.0] - 2026-11-11

- MINOR DH-20261111-CRM-GEOAPIFY-VISIT-089: coordenadas geográficas para visitas CRM mediante migración PostgreSQL nullable, validaciones y actualización de endpoints REST. Compatible con registros previos, realtime y DholeWeb 1.31.0.
- Ecosistema Dhole 1.32.0. CI y staging pendientes; despliegue productivo no autorizado.

## [1.18.0] - 2026-11-11

- MINOR DH-20261111-CRM-ACTIVITY-COMPLETE-EDIT-088: endpoint transaccional PUT para edición completa de actividades, minutas, acuerdos y compromisos, incluso finalizadas; autorización por scope y visibilidad, versiones optimistas, auditoría de cambios y recordatorios idempotentes.
- Ampliación sin pérdida de datos de crm_activity_notes a TEXT, compatible con REST y outbox/realtime existentes. Ecosistema Dhole 1.30.0; CI/staging pendientes; producción no autorizada.

## [1.17.1] - 2026-11-11

- PATCH DH-20261111-CRM-RESPONSIBLES-SCOPES-086: los responsables de actividades y seguimientos son usuarios activos habilitados por crm.activity.read, crm.activity.read-all o crm.followup.manage, según los permisos efectivos de Auth. No se exige rol Vendedor. Mantiene autorización para asignar a terceros, REST y SignalR.
- Ecosistema Dhole 1.29.1. CI de master en validación, staging aprobado y publicación productiva autorizada.

## [1.17.0] - 2026-11-11

- MINOR DH-20261111-CRM-LEAD-INSTITUTIONAL-087: backport sobre master para asignar Castro Fallas a prospectos en creación, reasignación y conversión a cuentas con vendedor institucional separado del usuario Auth.
- Incluye migración aditiva y pruebas; conserva registros existentes, REST y SignalR. Ecosistema 1.29.0, CI/staging pendientes, producción no autorizada.

## [1.16.0] - 2026-11-11

- MINOR DH-20261111-CRM-DOCUMENT-DROPZONE-086: mantiene validación de permisos por procedimiento específico, cuenta visible y scopes de edición; compatible con carga múltiple drag & drop en Web 1.28.0.
- Ecosistema Dhole 1.28.0, CRM 1.16.0; mantiene REST, Storage y SignalR, con CI/staging pendientes y producción no autorizada.

## [1.15.0] - 2026-11-11

- MINOR DH-20261111-CRM-PROCEDURE-ATTACHMENTS-085: autorización por procedimiento específico para documentos almacenados en Dhole Storage, con comprobación de visibilidad de la cuenta y permiso crm.account.update.
- Backport selectivo a master del release aprobado en develop/staging, preservando APIs REST, SignalR y releases anteriores.

## [1.14.0] - 2026-11-11

- MINOR DH-20261111-CRM-DOCUMENTS-084: autorización por registro CRM para consultar y adjuntar documentos vinculados a cuentas, prospectos, contactos, actividades y seguimientos; mantiene compatibilidad REST/SignalR y scopes de Storage.
- Ecosistema 1.26.0; compilación, CI y staging pendientes; sin autorización de despliegue a producción.

## [1.13.0] - 2026-11-10

- MINOR DH-20261110-CRM-LEAD-DUPLICATE-083: Bloquea prospectos duplicados entre vendedores por identificación fiscal o identidad comercial; 409 estructurado con propietario desde Auth; bloqueo transaccional, alertas idempotentes en outbox y compatibilidad REST/realtime.
- Versión global Dhole 1.25.0. Validación CI y staging pendiente; sin autorización para despliegue de producción en este cambio.

## [1.12.0] - 2026-11-10

- MINOR DH-20261110-CRM-ACCOUNT-CATEGORY-SCOPE-082: CRM protege la categoría en creación, edición y conversión de prospectos; sin crm.account.category.manage asigna categoría inicial conservadora y rechaza cambios no autorizados.
- Tests CI obligatorios y staging por validar. Merge a master autorizado expresamente.

## [1.11.0] - 2026-11-10

- MINOR DH-20261110-CRM-ACCOUNT-PROCEDURES-080 (master backport): CRUD REST autorizado por cuenta, múltiples procedimientos (nombre, detalle, equipo asignado), concurrencia optimista y migración PostgreSQL aditiva.
- Promoción aislada desde staging del feature 080 para no mezclar cambios de develop 1.24.0. Incluye base opt-in de Outbox/Redis Streams compatible con SignalR (esquema, productor y worker) sin activar flags de despliegue ni alterar contratos REST. Eventos de cuentas por transacción, idempotentes para los consumidores.
- Build y pruebas CI requeridos antes de despliegue automático en producción.

## [1.6.0] - 2026-11-10

- MINOR DH-20261110-CRM-CONTACTS-ROLE-MULTISELECT-079: Validación de responsables con roles de ventas y SuperUsuario activos provenientes de Auth; se conserva autorización por scopes en CRM.
- Se mantienen API REST y realtime existentes. Validación por CI y staging antes de confirmar despliegue.

## [1.5.1] - 2026-11-10

- PATCH DH-20261110-CRM-SELLERS-COMMITMENTS-078: la asignación a otro usuario exige rol Vendedor. Los compromisos vinculados a actividades pueden marcarse completos con crm.activity.update del responsable y autorización de registro, respetando historial antiguo y concurrencia.
- Ecosistema 1.20.1; CI y staging pendientes. REST y realtime sin cambios de contrato.

## [1.5.0] - 2026-11-10

- MINOR DH-20261110-CRM-AGENDA-UNIFIED-077: guarda minuta detallada y contactos participantes de actividades, admite creación para otros vendedores autorizados y filtra calendarios por vendedor; conserva lectura de agendas con crm.account.read-all y crm.lead.read-all.
- Sin migraciones de base ni cambios en contratos realtime; CI y staging previos a la promoción a master.

## [1.4.7] - 2026-11-10

- PATCH DH-20261110-CRM-GLOBAL-AGENDAS-076: lectura y creación de actividades de otros usuarios con crm.activity.read-all o ambos scopes crm.account.read-all y crm.lead.read-all; directorio Auth interno protegido para vendedores activos, preservando controles por registro, uso de usuarios activos y REST.
- Ecosistema Dhole 1.19.5; CI y staging pendientes, sin despliegue de producción.

## [1.4.6] - 2026-11-10

- PATCH DH-20261110-CRM-HISTORICAL-ACTIVITIES-075: permite registrar actividades CRM con fechas anteriores, conservando fechas UTC y marcando como completadas las que ya finalizaron. Las actividades completadas no generan recordatorios retroactivos. Mantiene reglas de fechas futuras de compromisos y seguimientos, permisos, minutas y las APIs existentes.
- Coordinado con DholeWeb/DholeSystem 1.17.18; sin migraciones de datos ni cambios de SignalR. CI y validación en staging pendientes.

## [1.4.5] - 2026-11-10

- DH-20261110-CRM-PROSPECT-SELLER-072: endpoint GET /leads/assigned-executives, resuelve nombres de vendedores de prospectos mediante Auth y verifica permisos de lectura por cada registro; respeta read-all y no expone prospectos ajenos.
- Sin migración de base de datos; creación y reasignación ya admiten executiveUserId y crm.lead.assign. Ecosistema Dhole 1.17.16.

## [1.4.4] - 2026-11-10

- DH-20261110-CRM-PROSPECT-ROUTES-QUOTES-069: normalización UPPER CASE de nombres de prospectos en creación y edición, endpoints autorizados de oportunidades y cotizaciones vinculadas al prospecto.
- Release global Dhole 1.17.15, sin migraciones.

## [1.4.3] - 2026-11-10

- PATCH DH-20261110-CRM-ACTIVITY-FULL-DETAIL-068: añade endpoints autorizados de solo lectura para consultar acuerdos generados por actividades y reconstruir su actividad principal desde el historial CRM. Traslada la implementación probada en develop, conservando los arreglos recientes de identidad comercial.
- Release global Dhole 1.17.14, sin migraciones ni modificaciones a NotificationsHub/SignalR.

## [1.4.2] - 2026-11-10

- PATCH DH-20261110-PRICING-CRM-REQUEST-IDENTITY-067: el selector autorizado de cuentas y prospectos permite resolver selectedClientId desde solicitudes existentes, sin perder filtros de permisos por cuenta, prospecto o vendedor y sin paginar fuera de su alcance. Release global Dhole 1.17.12, CI y staging pendientes.

## [1.4.1] - 2026-11-10
- PATCH DH-20261110-CRM-ACCOUNT-SEARCH-064: GET /api/crm/accounts busca por nombre comercial, razón social, cédula o identificación fiscal parcial y completa, con y sin guiones, puntos o espacios.
- Se respeta la autorización original, los filtros y la paginación SQL. Incluye registros históricos sin identificación normalizada, sin migraciones ni cambios a SignalR/REST. Ecosistema 1.17.9, candidato pendiente de CI/staging; sin autorización de producción.

## [1.4.0] - 2026-11-09
- Búsqueda autorizada de cuentas y prospectos desde solicitudes de Pricing y asignación comercial según CRM.

# Changelog

## [1.3.1] - 2026-11-08

- Corrige la falla de entrega de todos los recordatorios CRM: registra IConnectionMultiplexer antes de resolver RedisStreamPublisher en los workers.
- Evita falsos estados saludables: el worker exige un publicador Redis válido al iniciar, y continúa utilizando el outbox idempotente persistente para recuperación.
- Añade prueba con Redis real que resuelve la dependencia y publica un evento de notificación de prueba sin destinatario externo.

## [1.3.0] - 2026-11-07

- Programa avisos de CRM por sistema y correo antes y al inicio exacto de la actividad, con tolerancia a retrasos del planificador.
- Configura repetición de actividades y recordatorios periódicos hasta su resolución.
- Preserva entrega idempotente Redis/SignalR y reencola avisos tras modificar una actividad.
- Incluye migración y prueba PostgreSQL de recurrencia.

## [1.2.1] - 2026-11-05

- Alinea Dhole CRM al release global 1.3.1 y conserva flujos de staging y producción separados.
- Actualiza SemVer nativo y validación de versiones sin modificar la rama main.

## [1.2.0] - 2026-11-05

- Incorporates universal Dhole SemVer policy with GitHub Actions checks.
- Synchronizes service assembly metadata with the ecosystem version.
- Adds permanent Codex instructions and coordinated release requirements.
