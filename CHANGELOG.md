## [2.4.2] - 2026-12-30

- Aplica la clasificación y asignación de ventas según la relación Cliente y permite cuentas sin clasificar.

## [2.4.1] - 2026-12-29

- Expone la identidad de cuenta para vínculos QUO–IDTRA con las referencias verificadas de divisiones y prospectos convertidos.

## [2.4.0] - 2026-12-21 (candidato)

- Estado activo de divisiones CRM y selección/validación operativa de cuentas y divisiones autorizadas sin cambiar su pertenencia histórica.

## [2.3.12] - 2026-12-18

- Provide lightweight authorized Operations case customer options with SQL accent-insensitive commercial/legal name and document matching, without per-account executive lookups.
- Candidate: CI and staging pending; production not authorized.

## [2.3.11] - 2026-12-18

- Project institutional executives without Auth user validation; preserve service authorization and individual seller checks.
- Candidate 7.13.8: CI and staging pending.

## [2.3.10] - 2026-12-17

- Report machine-readable acceptance projection provisioning and transient Auth failures, including timeouts, without weakening scoped service authorization or executive identity checks.
- Coordinated ecosystem 7.13.3; CI and staging validation pending.

## [2.3.9] - 2026-12-17

- Require dedicated scoped acceptance credential or explicitly configured active service reader; remove acceptance actor fallback.
- Candidate only: fresh CI, authenticated staging and production recovery evidence pending.

## [2.3.8] - 2026-12-17

- Permit the dedicated active Operations acceptance reader to use a narrow internal scope while preserving key validation, fallback actor restrictions and exact account identity; audit reader authorization.
- Incomplete candidate only; no merge, staging or production validation yet.

## [2.3.7] - 2026-12-15

- Align component and native build metadata with coordinated Dhole 7.9.5 recovery; preserve existing application behavior and require CI/staging before production promotion.

## [2.3.6] - 2026-12-15

- Include registered address geographic hierarchy, postal code and country in authorized CRM document-party projections without changing account selection or address preference.

## [2.3.5] - 2026-12-14

- Resolve authorized operational party addresses from CRM for road documents, prefer unique BILLING then WORK, and preserve ambiguity.
- Coordinated ecosystem 7.0.37; CI and staging pending; no production authorization.

## [2.3.4] - 2026-12-13

- Align HTTP/1 and HTTP/2 request header limits with the bounded 128 KiB granular JWT budget used by Gateway and Auth. Retain all existing authorization, realtime and request body limits. CI/staging pending.

## [2.3.3] - 2026-12-13

- Isolate realtime durability scenarios in dedicated PostgreSQL test databases so the global outbox dispatcher does not claim unrelated integration-test events. Preserve all 1000-event, retry, DLQ and idempotency assertions; no runtime changes. Coordinated candidate 7.0.22, CI pending.

## [2.3.2] - 2026-12-13

- Correct release heading format and synchronize candidate versions for mandatory semantic-version validation.

## [2.3.1] - 2026-12-13

- Reconcile production deployment artifacts, health checks, lease and SLO safeguards with the granular CRM candidate. Preserve geography regression coverage with explicit route scopes, and archive master-only release evidence. CI and coordinated staging pending.

## [2.3.0] - 2026-12-13 (candidate batch 65)

- Require 19 exact scopes for followup policy, followup actions, reminders and outbox. Keep existing commercial access, conditional activity-owner/invitee authorization, version checks, recipient filtering, deduplication and delivery behavior. Replace the uncatalogued shared replay capability with two independently assignable scopes; no broad grants. Coordinated Auth and staging required.

## [2.2.0] - 2026-12-13 (candidate batch 61)

- Add 32 exact endpoint scopes for leads, lead contacts/addresses, commercial activities, bitacora, calendar and reporting; preserve original live Auth, record visibility, ownership, state and realtime logic.
- Keep existing dedicated lead mutations, activity creation/archive and technical lead realtime access unchanged. Auth migration, callers and staging require coordination.

## [2.1.1] - 2026-12-13 (candidate batch 57)

- Update real HTTP/realtime test identities with exact endpoint permissions; assert legacy-only read-all remains denied and cross-portfolio ownership remains enforced.

## [2.1.0] - 2026-12-13 (candidate batch 57)

- Require 28 independent account, contact and opportunity endpoint capabilities in addition to existing effective permission and record ownership checks.

## [2.0.0] - 2026-12-12 (partial candidate; not deployable)

- MAJOR, batch 36: require the dedicated CRM route inventory machine capability and exact source/target claims. Reject legacy and wildcard-only authorization, ordinary sessions and impersonation. Coordinate Gateway rollout; leave CRM business REST, gRPC, ownership, persistence and realtime contracts unchanged.

## [1.49.1] - 2026-12-10

- Corrige edición geográfica de ubicaciones de prospectos sin exigir coordenadas; conserva compatibilidad REST y realtime.

## [1.49.0] - 2026-12-10

- Actualiza Microsoft.Bcl.Cryptography a 10.0.16 para resolver GHSA-jhxf-6qff-p2jg.

- Filtros de fecha de creación y ubicación; búsqueda de direcciones en cuentas y prospectos.

## [1.48.1] - 2026-12-09

- PATCH: creación exclusiva Shipper sin categoría ni ejecutivo, sin registro de asignación ficticio; acceso del creador conservado y edición de cuentas sin clasificación permitida. Resto de relaciones conserva políticas de categoría y asignación. Migración amplía exclusivamente el CHECK de categoría sin modificar datos históricos. CI y staging pendientes.

## [1.48.0] - 2026-12-01

- Extend the existing authorized operations account picker with strict active-account Shipper, Consignee and Notify relationship filters and bounded batch identity verification. Other Pricing picker modes remain unchanged.

## [1.47.2] - 2026-12-01

- Route staging/production jobs to dedicated runner pools, coordinate shared host deployment leases and remove per-deploy image pruning. Preserve health checks, migrations and runtime contracts.

## [1.47.1] - 2026-12-01

- Use persistent local base-image and BuildKit cache on automatic staging deployments; refresh upstream base images on manual runs. Preserve database migrations, API/worker readiness and existing validation; record end-to-end 300-second SLO including runner queue when available.

## [1.46.0] - 2026-11-27

## [1.47.0] - 2026-11-27
- Account divisions with account-scoped operational contact memberships, relational migration, and compatible CRM Operations projections.


- MINOR: selector operativo de cuentas y proyección mínima de cuenta/contactos logísticos activos con scopes de Operations; no concede lectura general de CRM ni habilita prospectos por el scope operativo. CI y staging pendientes.

## [1.45.0] - 2026-11-24

- MINOR: contrato interno de contactos operativos limitado a la cuenta del caso previamente autorizado por Operations; valida clave de servicio y scope activo del solicitante en Auth. Reutiliza la proyección CRM y conserva los ACL de endpoints públicos.

## [1.44.1] - 2026-11-24 · DH-20261124-OPS-QUOTE-ACCEPTANCE-440

- PATCH: endpoint interno CRM admite resolver una QUO sin accountId únicamente si hay una cuenta activa con nombre exacto único; autoriza con clave interna y lector configurado o actor real verificado por Auth con crm.account.read-all, y confirma ejecutivo activo.
- Versiones coordinadas: Operations 0.19.0 → 0.19.1, CRM 1.44.0 → 1.44.1, Web/System 1.122.2 → 1.122.3. Pricing 1.28.0 y otros 12 componentes permanecen sin modificación.
- CI, staging y aceptación end-to-end pendientes. No se fusiona a master ni se despliega producción.

## [1.44.0] - 2026-11-23 · DH-20261123-OPS-AUTOSAVE-434

- MINOR candidato: contrato interno seguro de cuenta y ejecutivo para apertura automática de una QUO aceptada, sin crear usuarios ni duplicar CRM.
- Verifica clave de servicio, identidad real de Auth con permiso crm.account.read-all y ejecutivo activo; carecer de identidad válida impide la generación de expediente.
- CI .NET, contratos y versionamiento aprobados. Integración Redis/UI y staging no verificados.
- CRM 1.43.1 → 1.44.0; release global 1.122.0. PR borrador para develop, master/producción intactos.

## [1.43.1] - 2026-11-23 · DH-20261123-CRM-LEAD-AUDIT-431

- PATCH: historial persistente por prospecto con antes/después, actor Auth, fecha y paginación. Captura altas, ediciones, asignaciones, conversiones, archivos y ubicaciones en la transacción de PostgreSQL del evento.
- GET /api/crm/leads/{id}/change-history respeta los permisos de prospecto y su propietario. Migración con fecha real de creación para prospectos anteriores, sin inventar revisiones históricas; preserva Outbox/Inbox y REST.
- Coordinado con DholeWeb 1.120.10. CRM 1.43.0 → 1.43.1, versión global 1.120.10. CI y staging pendientes; producción no autorizada.

## [1.43.0] - 2026-11-22 · DH-20261122-OPS-CASE-OVERVIEW-414

- MINOR: consulta `GET /api/crm/accounts/labels?ids=...` para resolver nombres de cuentas en lotes (hasta 100 IDs) desde Operaciones; consulta con `CrmAccess.VisibleAccounts` y `crm.account.read`, sin filtrar cuentas ocultas.
- Respuesta mínima `id`, `displayName`, `legalName`; no expone documentos, contactos, datos comerciales ni modifica registros CRM.
- DholeCRMService 1.42.8 → 1.43.0, ecosistema 1.118.0 → 1.119.0. CI y staging pendientes; producción no autorizada.

## [1.42.8] - 2026-11-20 (DH-20261120-PRICING-CRM-PREFERRED-324 · integración de beneficios preferenciales en Pricing)

- PATCH: habilita integración de lectura ya existente de acuerdos comerciales CRM por cuenta visible; el endpoint conserva la autorización de cuentas y el solucionador de coincidencias. Indica CONNECTED en vez de NOT_CONNECTED, sin migraciones ni alteraciones de ventas/proveedores existentes.
- Coordinado con DholeWeb/DholeSystem 1.104.5; sin cambiar rutas REST, eventos SignalR ni outbox. Validación CI y staging pendiente.

## [1.42.7] - 2026-11-20 (DH-20261120-CRM-INVITEE-VISIBILITY-323 · nombres de invitados en calendario)

- PATCH: el endpoint de participantes resuelve con Auth el nombre de cada invitado interno autorizado, sin exponer el directorio; mantiene los invitados persistidos aun si Auth falla.
- Agenda compartida permite lectura a invitados internos con permisos de seguimiento/tareas respetando membresía del evento; REST y SignalR existentes conservados.
- Release coordinado: CRM 1.42.6 → 1.42.7, DholeSystem 1.104.2 → 1.104.3 y DholeWeb 1.104.1 → 1.104.3; otros 14 componentes sin cambios. CI y staging pendientes; producción no autorizada.

## [1.42.6] - 2026-11-20 (DH-20261120-CRM-INVITEE-SYNC-309 · promoción de persistencia de invitados CRM)

- PATCH: corrige la propagación de invitados añadidos a actividades hacia compromisos pendientes ya existentes, guardados atómicamente y con notificaciones durables idempotentes.
- La agenda Web conserva invitados seleccionados fuera de la primera página de Auth y verifica por GET la persistencia antes de confirmar actualizaciones; mantiene compatibilidad REST y SignalR.
- Coordinación global Web/System 1.42.5 → 1.103.21, CRM 1.42.5 → 1.42.6; no se arrastran cambios de módulos no relacionados. CI y staging obligatorios; producción autorizada mediante solicitud expresa de promoción a master.

## [1.42.5] - 2026-11-20 (DH-20261120-CRM-INVITEE-PERSISTENCE-296 · persistencia de invitados CRM)

- PATCH: corrige la propagación de invitados añadidos posteriormente a una actividad comercial hacia los compromisos de agenda vinculados, con persistencia atómica, deduplicación, historial y recordatorios outbox/realtime.
- Web mantiene visibles usuarios ya guardados aunque no aparezcan entre los primeros 100 del directorio Auth y verifica la persistencia después de actualizar invitados.
- Pruebas de regresión para invitados añadidos después de crear el acuerdo, idempotencia y acuerdos completados. CRM 1.42.4 → 1.42.5; Web/System 1.103.18 → 1.103.19. CI/staging pendientes, sin autorización de producción.

## [1.42.4] - 2026-11-20 (DH-20261120-CRM-AGREEMENT-INVITEES-295 · persistencia de invitados en acuerdos CRM)

- PATCH: los acuerdos convertidos en seguimientos heredan invitados internos de la actividad principal (creación, notas, conversión de nota y edición completa).
- Alta atómica de memberships, historial, invitaciones y avisos individuales con outbox. Los seguimientos antiguos abiertos recuperan sus invitados con migración aditiva PostgreSQL sin revertir bajas voluntarias.
- Los endpoints de seguimiento validan invitados con el directorio autorizado de Auth; errores de disponibilidad devuelven 503.
- Pruebas de persistencia con 2 usuarios, idempotencia, avisos y compromisos cerrados. Versiones: CRM 1.42.3 → 1.42.4, global 1.103.17. Se preserva el release de tarifas 1.42.3 ya integrado.

## [1.42.3] - 2026-11-19 (DH-20261119-CRM-TIERED-CHECK-293 · habilitar TIERED_SALE en PostgreSQL)

- PATCH: corrige la restricción ck_crm_preferential_rate_type que solo admitía seis tipos; añade TIERED_SALE, previamente admitido por el dominio y persistido en tier_sales_json.
- Migración EF Core aditiva no destructiva; PostgreSQL deja guardar ventas preferenciales por tramos para cargos existentes, conservando los registros previamente creados.
- Prueba de integración del CHECK en PostgreSQL; migrador de staging/producción aplica la migración antes de reiniciar API. Compatible con REST, CQRS, SignalR y outbox/inbox.
- Coordinado con DholeWeb/DholeSystem 1.103.16; pasar CI y staging antes del release master.

## [1.42.2] - 2026-11-19 (DH-20261119-CRM-INVITATIONS-SAVE-290 · guardado de actividades CRM con invitados)

- PATCH: valida invitados contra el mismo directorio Auth de usuarios internos activos con permisos efectivos de agenda que utiliza el selector, evitando una consulta adicional de permisos por cada invitado.
- Guarda memberships explícitos y genera invitaciones individuales durables mediante el outbox existente; conserva agenda compartida, SignalR, REST y permisos.
- Pruebas de dos invitados activos, usuario inválido, segunda página del directorio y lista vacía. Se distinguen fallos de Auth de validaciones funcionales.
- DholeCRMService 1.42.1 → 1.42.2; ecosistema DholeWeb/DholeSystem previsto 1.103.11. CI y staging pendientes; no se autoriza despliegue de producción.

## [1.42.1] - 2026-11-19 (DH-20261119-CRM-FOLLOWUP-EDIT-281 · edición completa de seguimientos)

- PATCH: incorpora PUT /api/crm/followups/{id}/details para modificar asunto, tipo, responsable, inicio, vencimiento, aviso anticipado, canal e invitados sin duplicar el registro. Conserva control de versión, permisos por ámbito, historial de auditoría y compatibilidad REST.
- Reprograma avisos del responsable e invitados mediante outbox/inbox durable; los mensajes del estado anterior quedan invalidados por TargetVersion. Respeta selección de correo, sistema o ambos en tareas CRM.
- Coordinado con DholeWeb/DholeSystem 1.103.4; CRM 1.42.0 → 1.42.1. CI y staging pendientes antes de cualquier promoción a master; sin autorización de producción.

## [1.42.0] - 2026-11-19 (DH-20261119-PRICING-CLIENT-COUNTRY-PROD-271 · Promoción de clasificación Incoterm por país del cliente)

- MINOR: libera de forma coordinada el campo aditivo countryId de cuentas y prospectos en /api/crm/pricing-client-options, preservando permisos y filtros.
- En master se incorpora el cambio previamente validado en develop. Web y System avanzan 1.100.0 → 1.101.0; CRM 1.41.0 → 1.42.0. Sin migraciones ni modificación de eventos realtime.
- Release de staging seguido de promoción de master con autorización del usuario.

## [1.41.0] - 2026-11-19 (DH-20261119-CRM-PREFERENTIAL-MATCH-270 · tarifas preferenciales por servicio y coincidencia más específica)

- MINOR: agrega ServiceCodes opcionales y migración PostgreSQL aditiva para acuerdos preferenciales por modalidad, servicio, equipo, puerto, naviera e Incoterm.
- Permite coexistencia de reglas generales y específicas; conflictos solamente por ámbito idéntico y fechas solapadas.
- Nuevo resolvedor REST seguro GET /accounts/{id}/commercial-benefits/resolve devuelve la tarifa más específica vigente para un concepto y una combinación.
- Los costos de Pricing y las APIs anteriores no cambian; la aplicación automática en el wizard de cotizaciones sigue siendo una integración separada.
- DholeCRMService 1.40.0 → 1.41.0; DholeWeb/DholeSystem 1.99.0 → 1.100.0, release coordinado sujeto a CI y staging.

## [1.40.0] - 2026-11-19 (DH-20261119-PRICING-CLIENT-COUNTRY-269 · País del cliente para perspectiva Incoterm)

- MINOR: `GET /api/crm/pricing-client-options` incorpora `countryId` para cuentas y prospectos visibles, sin cambiar filtros de acceso, paginación ni contrato existente.
- Pricing utiliza el país registrado de CRM para clasificar importación/exportación/tránsito según POL y POD. Sin migraciones; los campos existentes mantienen compatibilidad.
- DholeCRMService 1.39.0 → 1.40.0; ecosistema Web/System 1.98.1 → 1.99.0. CI y staging pendientes antes de master.

## [1.39.0] - 2026-11-19 (DH-20261119-CRM-PREFERENTIAL-SCOPE-267 · Condiciones preferenciales por naviera e Incoterm)

- MINOR: acuerdos de CRM vinculados a cuenta y grupo ahora admiten naviera e Incoterm opcionales como ámbito comercial persistente.
- Migración PostgreSQL aditiva, validación de Incoterm, detección de superposición y preservación de acuerdos históricos sin restricciones.
- Costos base de Pricing inalterados; sigue sin aplicación automática de beneficios a cotizaciones.
- DholeCRMService 1.38.0 → 1.39.0; DholeWeb/DholeSystem 1.97.7 → 1.98.0. Integración en develop, CI y staging pendientes; sin despliegue a producción.

## [1.38.0] - 2026-11-18

### Added
- CRM prospect initial notes, acquisition detail, optional contacts and hierarchical addresses, including first creation.
- Dedicated prospect contact endpoints with scope checks, optimistic versioning and single-primary constraint.
- Transactional contact and address transfer on prospect conversion while preserving contact identity.
- Prospect list realtime writes continue through CRM durable Outbox; REST remains backwards compatible.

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
- DholeCRMService 1.34.1 → 1.34.2; Web 1.67.0 → 1.67.1; ecosistema 1.70.1 → 1.70.2. CI y staging antes de master y producción.

## [1.34.1] - 2026-11-16 (Completar actividades con hora del servidor)

- PATCH DH-20261116-CRM-ACTIVITY-COMPLETE-175: POST /api/crm/activities/{id}/complete acepta occurredAt opcional y registra la hora UTC del servidor cuando viene sin fecha; sigue rechazando instantes futuros o sin UTC. Normaliza el alias heredado Completed a COMPLETED sin saltarse la verificación del resultado activo en Config y devuelve errores diferenciados.
- Pruebas unitarias de timestamp ausente, pasado, futuro, Kind local y normalización de resultados. CRM 1.34.0 → 1.34.1, Web 1.62.7 → 1.62.8, DholeSystem/ecosistema 1.63.9 → 1.63.10. Compatibilidad REST, ACL, Outbox y SignalR conservadas; CI y staging requeridos antes de producción.

## [1.34.0] - 2026-11-16 (Inventario protegido para API Manager)

- MINOR DH-20261116-API-ROUTES-DEFAULTS-165: expone catálogo runtime de rutas del servicio por JWT con scope integrations.thirdparty.manage; no habilita operaciones externas ni requiere Swagger en producción.
- Conserva autorización existente y oculta rutas internas, credenciales y health.

## [1.33.0] - 2026-11-14 (API Manager route discovery)

- MINOR: inventario interno de rutas REST reales protegido por integrations.thirdparty.manage; no expone endpoints ni privilegios a terceros.
- Release global Dhole 1.56.0; conserva endpoints CRM y SignalR actuales.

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

- PATCH DH-20261113-CRM-AGENDA-NOTES-FILTERS-136: sincroniza versión del servicio CRM para la separación visual de notas y agenda en DholeWeb. Sin cambios de contrato o modelo de datos: se reutilizan GET /activities/bitacora, filtros por cliente/prospecto, responsable, tipo y fechas y la resolución de identidades autorizadas. Se mantienen permisos, REST, SignalR, Outbox/Inbox y documentos.
- Coordinado con DholeWeb 1.49.0 y DholeSystem/ecosistema 1.49.0. CI y staging pendientes; producción no autorizada.

## [1.28.3] - 2026-11-13

- PATCH DH-20261113-PRODUCTION-DEPLOY-SKIP-135: elimina exclusiones de commits [no-prod] que dejan el despliegue de CRM en Skipped. Push a master ejecuta compilación, migraciones, despliegue y health checks. Sin cambios funcionales REST/SignalR ni modelo de datos.
- Auth 1.9.2 → 1.9.3, CRM 1.28.2 → 1.28.3, Web 1.48.3 → 1.48.4 y ecosistema 1.48.3 → 1.48.4. CI y staging antes de producción; publicación solicitada el 2026-11-13.

## [1.28.2] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-ACL-134: el listado y detalle de Bitácora verifican visibilidad de prospectos, incluso al contar con permisos globales de bitácora. No expone datos de prospectos no autorizados.
- Conserva actividades completadas, cuentas, adjuntos, REST, SignalR y Outbox. Auth 1.9.1 → 1.9.2; CRM 1.28.1 → 1.28.2; Web 1.48.2 → 1.48.3; ecosistema 1.48.2 → 1.48.3. CI y staging requeridos; producción no autorizada.

## [1.28.1] - 2026-11-13

- PATCH DH-20261113-CRM-COMMERCIAL-LOG-FILTER-133: sincronización universal de versionamiento para completar el release de Bitácora CRM (filtros de tipo visibles desde el primer acceso) tras la integración inicial 131, sin nuevas mutaciones en permisos o contratos del servicio.
- Auth 1.9.0 → 1.9.1; CRM 1.28.0 → 1.28.1; Web 1.48.0 → 1.48.2; ecosistema 1.48.0 → 1.48.2. Producción no autorizada.

## [1.28.0] - 2026-11-13

- MINOR DH-20261113-CRM-COMMERCIAL-LOG-131: `GET /api/crm/activities/bitacora` consulta exclusivamente actividades completadas con filtros de fecha, tipo, responsable, cliente y prospecto; preserva visibilidad de grupos de cuentas y acceso restringido al responsable.
- Nuevos scopes Auth `crm.bitacora.read`/`read-all` y compatibilidad con permisos previos. Acceso a notas, participantes y adjuntos existentes sin duplicar actividades ni emitir notificaciones; agenda REST existente sigue disponible.
- CRM 1.27.4 → 1.28.0, Web 1.47.4 → 1.48.0, Auth 1.8.1 → 1.9.0, ecosistema 1.48.0. Producción no autorizada.

## [1.27.4] - 2026-11-13

- PATCH DH-20261113-CRM-DRAFT-RECOVERY-130: incrementa la versión del componente CRM como parte del release coordinado Web/CRM/System. La protección y recuperación de borradores es local en DholeWeb; no se alteran endpoints, esquema, ACL, SignalR ni Outbox de CRM.
- DholeCRMService 1.27.3 → 1.27.4; DholeWeb 1.47.3 → 1.47.4; ecosistema 1.47.3 → 1.47.4. CI, compilación, pruebas y staging pendientes. Producción no autorizada.

## [1.27.3] - 2026-11-12

- PATCH DH-20261112-CRM-ACTIVITY-PRODUCTION-129: publicación expresamente autorizada de la corrección `DH-20261112-CRM-ACTIVITY-DB-CONSTRAINT-128` validada en CI y staging. Sin cambios funcionales adicionales; se mantienen REST, SignalR, Outbox y registro histórico.
- Web 1.47.2 → 1.47.3; CRM 1.27.2 → 1.27.3; ecosistema 1.47.2 → 1.47.3. La integración sigue el orden develop → staging → master → producción.

## [1.27.2] - 2026-11-12

- PATCH DH-20261112-CRM-ACTIVITY-DB-CONSTRAINT-128: corrige HTTP 409 al guardar «Seguimiento comercial», WhatsApp, Recomendación y Oferta, extendiendo la restricción real `ck_crm_activity_type` de PostgreSQL mediante migración EF Core reversible sin pérdida de actividades.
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

- PATCH DH-20261112-CRM-DRAFT-DHMODAL-111: versión de CRM coordinada con la corrección frontend de recuperación de borradores mediante DhModal, sin confirmaciones nativas.
- Sin cambios en endpoints, esquema, migraciones, contratos, scopes ni SignalR. Requiere DholeWeb 1.40.1 y manifiesto global 1.40.1.

## [1.24.0] - 2026-11-11

- MINOR DH-20261111-CRM-DRAFT-RECOVERY-109: versión coordinada de CRM con el nuevo mecanismo de recuperación de formularios de DholeWeb 1.39.0. Sin cambios a endpoints, modelo de datos o comportamiento de API: los borradores se conservan localmente en Web hasta confirmar la operación CRM por REST, manteniendo los canales realtime actuales.
- DholeCRMService 1.23.0 → 1.24.0; ecosistema 1.39.0. CI y staging pendientes, sin autorización para despliegue en producción.

## [1.23.0] - 2026-11-11

- MINOR DH-20261111-CRM-ACCOUNT-INLINE-RELATIONS-107: permite registrar contactos y direcciones opcionales al crear una cuenta en una sola transacción EF Core. Incluye permisos, validación de país, contactos principales y jerarquías geográficas, sin alterar las APIs REST existentes.
- La creación de cuentas sin contactos ni direcciones conserva su funcionamiento previo. CRM 1.22.0 → 1.23.0; versión global del ecosistema Dhole 1.38.0. CI y staging pendientes; no se autoriza despliegue a producción.

## [1.22.0] - 2026-11-11

- MINOR DH-20261111-CRM-QUOTE-MULTI-CONTACTS-102: configuración por cuenta de todos los destinatarios de cotizaciones futuras. Elimina el selector de QUO y permite elegir varios contactos con DhMultiSelect; se preservan las opciones solo vendedor o cliente con CC vendedor asignado.
- CRM guarda y valida la lista y migra el contacto único anterior; Pricing comprueba todos los contactos antes de preparar el PDF y envía los correos mediante el Outbox idempotente. APIs REST y arquitectura realtime compatibles.
- Versión global Dhole 1.35.0. CI y staging pendientes; no desplegar a producción sin autorización.

## [1.21.0] - 2026-11-11

- MINOR DH-20261111-CRM-VISIT-LOCATIONS-096: ubicaciones registradas de prospectos, endpoint REST protegido por scopes y titularidad, migración aditiva crm_lead_addresses, coordenadas opcionales y notificación de cambios de prospecto mediante outbox existente.
- Selector de ubicaciones desde clientes y prospectos en DholeWeb 1.34.0, geocodificación Geoapify con fallback de búsqueda y mensajes de diagnóstico. Ecosistema 1.34.0; pendiente validación integrada y staging.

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

## [1.17.0] - 2026-11-11

- MINOR DH-20261111-CRM-LEAD-INSTITUTIONAL-087: permite seleccionar Castro Fallas como vendedor institucional de prospectos y reasignarlos, manteniendo un Auth responsable, scopes y auditoría.
- Migración aditiva del indicador, listado y duplicados con etiqueta institucional, conversión segura de prospecto a cuenta; conserva cambios de responsables por scopes de 1.16.1, REST y SignalR. Ecosistema Dhole 1.29.0. CI/staging pendientes, producción no autorizada.

## [1.16.1] - 2026-11-11

- PATCH DH-20261111-CRM-RESPONSIBLES-SCOPES-086: responsables de actividades y seguimientos validados mediante scopes efectivos de Auth (crm.activity.read, crm.activity.read-all, crm.followup.manage) sin exigir rol comercial; preserva controles de delegación y corrige comprobaciones nulas de calendario.
- Ecosistema 1.28.1, REST/SignalR compatibles; CI/staging pendientes, sin autorización productiva.

## [1.16.0] - 2026-11-11

- MINOR DH-20261111-CRM-DOCUMENT-DROPZONE-086: soporte autorizado de documentos por procedimiento y su cuenta, compatible con drag & drop sin límite fijo de archivos; conserva REST/SignalR y permisos CRM.
- Ecosistema Dhole 1.28.0; DholeWeb 1.28.0. CI y staging pendientes, producción no autorizada.

## [1.15.0] - 2026-11-11

- MINOR DH-20261111-CRM-PROCEDURE-ATTACHMENTS-085: autorización CRM de documentos específicos por procedimiento y cuenta visible, sin exponer archivos de cuentas ajenas; validación del permiso crm.account.update para carga en Storage.
- Reutiliza endpoints REST y Outbox/SignalR existentes. Ecosistema 1.27.0; CI/staging pendientes y despliegue productivo no autorizado.

## [1.14.0] - 2026-11-11

- MINOR DH-20261111-CRM-DOCUMENTS-084: autorización por registro CRM para consultar y adjuntar documentos vinculados a cuentas, prospectos, contactos, actividades y seguimientos; mantiene compatibilidad REST/SignalR y scopes de Storage.
- Ecosistema 1.26.0; compilación, CI y staging pendientes; sin autorización de despliegue a producción.

## [1.13.0] - 2026-11-10

- MINOR DH-20261110-CRM-LEAD-DUPLICATE-083: Bloquea prospectos duplicados entre vendedores por identificación fiscal o nombre comercial, devuelve HTTP 409 con vendedor asignado, protección transaccional y aviso durable por outbox.
- Ecosistema Dhole 1.25.0; validaciones CI y staging pendientes. Sin despliegue de producción aprobado.

## [1.12.0] - 2026-11-10

- MINOR DH-20261110-CRM-ACCOUNT-CATEGORY-SCOPE-082: El API de CRM impide cambiar la categoría sin crm.account.category.manage, incluso en solicitudes directas y conversiones; el alta sin permiso asigna nivel inicial seguro.
- CI y validación en staging pendientes; sin despliegue de producción autorizado.

## [1.11.0] - 2026-11-10

- MINOR DH-20261110-CRM-ACCOUNT-PROCEDURES-080: registra múltiples procedimientos específicos por cuenta con nombre, detalle y equipo asignado, CRUD REST autorizado por cuenta y concurrencia optimista.
- Migración PostgreSQL aditiva; las mutaciones reutilizan la invalidación duradera de la cuenta por Outbox/SignalR cuando está habilitada. Requiere validación CI y staging antes de promover a master.

## [1.10.0] - 2026-11-10

- MINOR DH-20261110-CRM-CONTACTS-SELLERS-078: la validación de asignación comercial admite roles activos Vendedor, Vendedores, Vendedor Supervisor, Vendedor Jefe y SuperUsuario de Auth. Complementa las verificaciones de vendedor ya existentes en 1.9.3.
- Preserva acceso de lectura, actividades previas, endpoints REST, SignalR y notificaciones.

## [1.9.3] - 2026-11-10

- PATCH DH-20261110-CRM-SELLERS-COMMITMENTS-078: exige rol Vendedor para asignar actividades y seguimientos a otros usuarios. Permite completar compromisos vinculados a la actividad propia usando crm.activity.update, incluidos vínculos históricos confirmados en el historial de creación; conserva permisos, concurrencia y auditoría.
- Release global 1.20.1; contratos REST existentes y realtime conservados; CI y staging pendientes.

## [1.9.2] - 2026-11-10

- PATCH DH-20261110-CRM-GLOBAL-AGENDAS-076: autoriza consultar agendas y crear actividades de otros vendedores con crm.activity.read-all o la combinación crm.account.read-all + crm.lead.read-all; mantiene la verificación de clientes/prospectos, usuarios activos y permisos de escritura. Habilita directorio interno protegido para estos scopes.
- Ecosistema 1.19.5; pruebas de compilación, CI y staging pendientes.

## [1.9.1] - 2026-11-10

- PATCH DH-20261110-CRM-HISTORICAL-ACTIVITIES-075: permite registrar actividades CRM con fechas anteriores, conservando fechas UTC y marcando como completadas las que ya finalizaron. Las actividades completadas no generan recordatorios retroactivos. Mantiene reglas de fechas futuras de compromisos y seguimientos, permisos, minutas y las APIs existentes.
- Coordinado con DholeWeb/DholeSystem 1.19.4; sin migraciones de datos ni cambios de SignalR. CI y validación en staging pendientes.

## [1.9.0] - 2026-11-10

- MINOR DH-20261110-CRM-AGENDA-RECONCILED-070: compromisos asociados a actividad principal, lectura retrocompatible, reapertura y seguimiento de estado; contactos y minuta en actividades CRM.
- Migración PostgreSQL aditiva; conserva las correcciones de CRM-PROSPECT-SELLER-072. Web/System 1.19.0; CI y staging pendientes.

## [1.8.1] - 2026-11-10

- DH-20261110-CRM-PROSPECT-SELLER-072: endpoint GET /leads/assigned-executives, resuelve nombres de vendedores de prospectos mediante Auth y verifica permisos de lectura por cada registro; respeta read-all y no expone prospectos ajenos.
- Sin migración de base de datos; creación y reasignación ya admiten executiveUserId y crm.lead.assign. Ecosistema Dhole 1.18.2.

## [1.8.0] - 2026-11-10

- MINOR DH-20261110-CRM-ADMIN-CALENDAR-069: permite a administradores activos consultar todas las agendas de CRM y los seguimientos automáticos, con detalles históricos y directorio filtrado por Auth. Lectura ampliada con roles vigentes, sin alterar autorización de escritura.
- Conserva íntegramente CRM 1.7.6 de rutas y cotizaciones comerciales de prospectos; Auth 1.6.0, Web/System 1.18.0. CI y staging pendientes.

## [1.7.6] - 2026-11-10

- DH-20261110-CRM-PROSPECT-ROUTES-QUOTES-069: normalización UPPER CASE de nombres de prospectos en creación y edición, endpoints autorizados de oportunidades y cotizaciones vinculadas al prospecto.
- Release global Dhole 1.17.13, sin migraciones.

## [1.7.5] - 2026-11-10

- PATCH DH-20261110-PRICING-CRM-REQUEST-IDENTITY-067: el selector autorizado de cuentas y prospectos permite resolver selectedClientId desde solicitudes existentes, sin perder filtros de permisos por cuenta, prospecto o vendedor y sin paginar fuera de su alcance. Release global Dhole 1.17.12, CI y staging pendientes.

## [1.7.4] - 2026-11-10
- PATCH DH-20261110-CRM-ACTIVITY-FULL-DETAIL-066: API de solo lectura para recuperar los compromisos creados desde actividades y la actividad principal de cada seguimiento derivado. Reconstrucción de vínculos mediante historial histórico existente, sin migraciones ni pérdida de datos.
- Respeta autorización CRM por propietario, cuenta y actividad. Endpoints GET /activities/{id}/commitments y GET /followups/{id}/parent-activity; versiones DholeWeb/DholeSystem 1.17.11; pendientes CI y staging.

## [1.7.3] - 2026-11-10
- PATCH DH-20261110-CRM-ACCOUNT-SEARCH-064: GET /api/crm/accounts busca por nombre comercial, razón social, cédula o identificación fiscal parcial y completa, con y sin guiones, puntos o espacios.
- Se respeta la autorización original, los filtros y la paginación SQL. Incluye registros históricos sin identificación normalizada, sin migraciones ni cambios a SignalR/REST. Ecosistema 1.17.9, candidato pendiente de CI/staging; sin autorización de producción.

## [1.7.2] - 2026-11-09
- PATCH: add authenticated read-scope GET /api/crm/accounts/realtime-access and /api/crm/leads/realtime-access. REST endpoints return no customer or lead fields.
- Durable transactional accountlist/leadlist invalidations for accounts and lead create/update/assign/archive/convert via existing CRM outbox and NotificationsHub, no new hub. Staging Compose sourced from DholeSystem/develop.
- Ecosystem 1.16.1; master/production unchanged.

## [1.7.0] - 2026-11-09
- Nuevo buscador unificado de cuentas y prospectos para cotizaciones de Pricing, limitado a registros CRM visibles y con vendedor asignado desde Auth.

# Changelog

## [1.6.0] - 2026-11-09 (NotificationsHub universal realtime pilot; candidate)

- MINOR: retain domain Outbox/REST producer and scoped access under the existing NotificationsHub delivery model; CustomCodeFramework untouched.
- Ecosystem candidate 1.14.0 / 16 Dhole repositories, release `rt-20261107-01` in isolated branch `feature/rt-notificationshub-20261109-01`.
- Staging deployment, operational audit and final integration remain pending. Production flags OFF.


## [1.5.6] - 2026-11-08 (Dhole realtime coordinated hardening)

- PATCH alignment to ecosystem 1.13.15 / rt-20261107-01; F2/F6 read-only AOF attestation and F10 branch retention hardening in DholeSystem.
- Candidate unchanged in functionality; all realtime flags remain OFF; F6/F7/F8 formal gates and F9/F10 promotion pending.



## [1.5.5] - 2026-11-08 (F9 candidate, F3 WSS review waiver)

- Incremento PATCH del release global 1.13.14 por política F9 de revisión de evidencia WSS ya aprobada en CI. No implica aprobar F3 staging, activar realtime ni desplegar. Sin cambios de negocio en este componente.




## [1.5.4] - 2026-11-08 (realtime F3, release candidato)

- Se sincroniza SemVer PATCH y la versión global Dhole 1.13.13 por el nuevo ensayo automático TLS/WSS con Traefik en DholeApiGateway. Sin cambios funcionales adicionales en este componente, sin merge ni despliegue.


## [1.5.3] - 2026-11-08 (F6/F9 staging-audit candidate)

- Sincroniza Dhole Realtime `rt-20261107-01` a versión global `1.13.12` tras incorporar auditoría real de persistencia en staging. PATCH 1.5.2 → 1.5.3; no modifica rutas, eventos, datos, contratos REST ni flags. No se fusiona hasta completar gates formales.



## [1.5.2] - 2026-11-08 (candidato F9, sin publicar)

- Sincroniza release global `rt-20261107-01` a `1.13.11` tras resolver los hallazgos de CI de Config, Reports y Gateway. Bump PATCH de DholeCRMService `1.5.1` a `1.5.2`, sin modificar REST, eventos, precios ni datos; flags realtime OFF y PR F9 aún DRAFT.



## [1.5.1] - 2026-11-08 (candidato F9, sin publicación)

- Sincroniza metadatos de versión global del batch Dhole Realtime `rt-20261107-01` a `1.13.10`; actualización PATCH independiente de DholeCRMService `1.5.0` → `1.5.1`. No cambia contratos REST, datos, lógica de negocio ni flags; requiere gates F0–F8 y CI de SHA final antes de merge.


- F7 C08 (candidato NO desplegado): 10 carreras de escritura entre dos clientes TestServer con mismo actor, PostgreSQL real, HTTP 409 para revisión obsoleta, una salida Outbox por versión y cero duplicados; CI #42511869179 PASS. No equivale a usuarios distintos ni staging real; versión 1.5.0 sigue candidata sin publicación.


## [1.5.0] - 2026-11-08 (candidato F6.01, SIN PUBLICAR)

- F6.01: añade invalidaciones realtime transaccionales para crear cuentas, registrar actividad comercial de cuenta, actualizar logo, archivar y reasignar cuentas CRM; una operación de negocio y su evento Outbox se confirman juntos con permisos existentes.
- Cada evento utiliza un tipo de la allowlist y una versión monotónica de recurso; no contiene campos del cliente. El publicador sigue apagado hasta aprobación explícita del release.
- Pruebas de operaciones HTTP reales de CRM con PostgreSQL y TestServer para prevenir pérdida/duplicación de eventos. Requiere cobertura completa de mutaciones, reconciliación WSS y revisión de gates para aprobar F6.01.
- Versión de componente 1.4.0 -> 1.5.0 en rama intermedia, versión global candidata 1.13.0 sin publicar; no modifica develop/master ni producción.


## [1.4.0] - 2026-11-07 (candidato aislado, NO liberado)

- Preparación técnica F5, sin gate aprobado: el PATCH real de cuenta CRM persiste actualización, historial y evento mínimo `crm.account.updated.v1` en una sola transacción PostgreSQL bajo flags de release.
- El publicador exige además `Realtime:BatchApproved` y `Realtime:ReleaseId=rt-20261107-01`; pruebas de 20 actualizaciones reales con 20 registros Outbox, sin exposición de campos personales.
- F5 permanece BLOQUEADA hasta gates F0-F4, permisos reales, WSS/Traefik y prueba de dos usuarios con reconexión/rollback en staging; la release sigue sin desplegar.
- F2 piloto de durabilidad de realtime: tablas PostgreSQL separadas `crm_realtime_outbox/inbox` con índices, leases recuperables y DLQ; la infraestructura original de recordatorios CRM permanece intacta.
- Productor transaccional y publicador Redis Streams con reintentos exponenciales y jitter; consumo de prueba idempotente con ACK después del commit.
- Worker registrado **apagado por defecto**; requiere `Features:UniversalRealtimeEnabled=true` y `Realtime:Outbox:Enabled=true` tras completar F0-F10 y aprobación de batch.
- Pruebas de F2 aisladas: 11/11 PASS con PostgreSQL 17/Redis 7 y ASP.NET TestServer real en run 42485087251 (SHA ec4bf2c01b4d4a84eff4a1358187b6ac37c4ec78). Confirma HTTP 201 y Outbox transaccional pese a fallo simulado del publicador Redis y GET 200 posterior. No equivale a prueba de endpoints CRM comerciales en staging.
- No considerar F2 aprobada hasta evidencia operativa de REST real, AOF/backup/retención, recuperación y seguridad en staging y F0/F1 aprobados.
- Ningún cambio directo a `develop`, `master`, `main`, ni despliegue.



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
