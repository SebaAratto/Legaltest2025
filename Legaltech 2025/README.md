# Legaltech 2025

Proyecto de escritorio multiplataforma para gestión judicial y documental para abogados.

## Funcionalidades principales
- Revisión automática de causas (simulada)
- Seguimiento y alertas de plazos críticos
- Gestión documental con plantillas
- Modo offline y sincronización
- Búsqueda avanzada en expedientes
- Panel de control con indicadores
- Seguridad: AES-256, 2FA, permisos por rol

## Tecnologías
- C# (.NET 8), MVVM
- WPF/MAUI (interfaz)
- SQLite local, PostgreSQL remoto

## Estructura básica
- src/Models: Entidades de dominio
- src/ViewModels: Lógica de presentación
- src/Views: Vistas (UI)
- src/Services: Servicios de negocio
- src/Utils: Utilidades (seguridad, etc.)
- src/Templates: Plantillas legales

## Personalización y puntos de extensión
- Agregar nuevos módulos en src/Modules
- Personalizar plantillas en src/Templates
- Mejorar seguridad en src/Utils/SeguridadUtil.cs

## Mejoras sugeridas
- Implementar autenticación 2FA real (ej. TOTP)
- Usar almacenamiento seguro para claves
- Sincronización robusta con control de conflictos
- Auditoría de accesos y acciones
- Modularización para facturación, CRM, IA

---

Documentación y comentarios en el código explican la lógica y puntos de personalización.
