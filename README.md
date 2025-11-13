# 🚀 Blazor Base App (.NET 9 · Blazor WebAssembly)

![C#](https://img.shields.io/badge/C%23-68217A?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 9](https://img.shields.io/badge/.NET_9-6C63FF?style=for-the-badge&logo=dotnet&logoColor=white)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor_WebAssembly-512BD4?style=for-the-badge&logo=blazor&logoColor=white)
![MudBlazor](https://img.shields.io/badge/MudBlazor-5C2D91?style=for-the-badge&logo=materialdesign&logoColor=white)
![FluentValidation](https://img.shields.io/badge/FluentValidation-6DA55F?style=for-the-badge&logo=.net&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-F9C6D4?style=for-the-badge)
![Author](https://img.shields.io/badge/Author-Lorainne_Navarro-F4A7B9?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Ready_to_use-success?style=for-the-badge)


Este proyecto es una plantilla base desarrollada en Blazor WebAssembly con .NET 9, pensada para iniciar aplicaciones modernas con autenticación, 
validación, manejo de temas, y comunicación con API mediante servicios reutilizables.

## 🧩 Características principales
- 🔐 **Autenticación JWT**: Login, registro, cierre de sesión y refresh token.
- 🌓 **Modo claro/oscuro**: Cambio de tema dinámico con persistencia local.
- ⚙️ **Arquitectura modular:** Separación clara por responsabilidades. 
- 🧠 **Validaciones centralizadas:** Implementadas con FluentValidation.
- 💾 **Manejo de sesión local** : Integración con Blazored.LocalStorage. 
- 🎨 **Interfaz moderna:** Construida con MudBlazor (Material Design).
- 🌐 **HTTP Adapter reutilizable:** Cliente genérico para comunicación con backend APIs.  

## 🧱 Arquitectura del Proyecto
La estructura del proyecto está organizada por responsabilidades para mantener una alta cohesión y bajo acoplamiento:

```plaintext
📁 BlazorBaseApp
│
├── 📁 Common
│   └── LocalStorageKeys.cs               # Claves centralizadas para LocalStorage
│
├── 📁 Components
│   ├── 📁 Layout                         # Layouts principales y estructurales
│   │   ├── EmptyLayout.razor
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   │
│   ├── CustomContentDialog.razor         # Cuadro de diálogo reutilizable
│   ├── CustomInput.razor                 # Componente de entrada personalizado
│   ├── CustomSelect.razor                # Componente select genérico
│   ├── Loading.razor                     # Indicador de carga global
│   ├── NotFound.razor                    # Página de error 404
│   └── RedirectToLogin.razor             # Redirección automática al login
│
├── 📁 Dtos
│   ├── 📁 Request                        # Modelos enviados al backend
│   ├── 📁 Response                       # Modelos recibidos del backend
│   └── 📁 Shared                         # Modelos y utilidades compartidas entre Request/Response
│       ├── ErrorResponse.cs              # Modelo de respuesta de error del backend
│       └── RegexPattern.cs               # Expresiones regulares reutilizables para validación
│
├── 📁 Pages
│   ├── 📁 Popups                         # Ventanas modales reutilizables
│   │   └── ChangePasswordPopup.razor
│   │
│   ├── Counter.razor                     # Página de ejemplo (plantilla Blazor)
│   ├── Home.razor                        # Dashboard principal post-login
│   ├── LoginPage.razor                   # Página de inicio de sesión
│   ├── RegisterPage.razor                # Página de registro
│   └── Weather.razor                     # Ejemplo de API externa
│
├── 📁 Services
│   ├── 📁 Http                           # Adaptadores HTTP
│   │   ├── HttpAdapterClient.cs
│   │   └── HttpResponseWrapper.cs
│   │
│   ├── 📁 Interfaces                     # Definición de contratos de servicio
│   │   ├── IDialogConfirmService.cs
│   │   ├── IHttpAdapter.cs
│   │   ├── ILoginService.cs
│   │   ├── IThemeService.cs
│   │   ├── IToastService.cs
│   │   └── ITokenRefresher.cs
│   │
│   ├── AuthenticationProviderJWT.cs      # Proveedor de autenticación JWT
│   ├── DialogConfirmService.cs           # Servicio de confirmaciones modales
│   ├── LoginService.cs                   # Manejo de login, registro y sesión
│   ├── ThemeService.cs                   # Cambio de tema (claro/oscuro)
│   ├── ToastService.cs                   # Servicio de notificaciones
│   ├── TokenRefreshService.cs            # Manejo del refresh token
│   └── ServicesDependencyInjection.cs    # Registro de servicios en DI
│
├── 📁 Shared
│   ├── InputTypeEnum.cs                  # Enumeración de tipos de entrada
│   ├── MaskPatterns.cs                   # Máscaras de texto reutilizables
│   └── RegexPatterns.cs                  # Expresiones regulares comunes
│
├── 📁 Validators
│   ├── ChangePasswordValidator.cs        # Validación de cambio de contraseña
│   ├── LoginValidator.cs                 # Validación de credenciales
│   ├── PropertyValidator.cs              # Validaciones genéricas
│   ├── RegisterValidator.cs              # Validación de registro
│   └── UserValidateValidator.cs          # Validación personalizada de usuario
│
├── App.razor                             # Componente raíz de la aplicación
├── Program.cs                            # Configuración de arranque y DI
├── _Imports.razor                        # Importaciones globales
└── README.md

```


---

## ⚙️ Tecnologías y Paquetes Usados

| Paquete | Descripción |
|----------|--------------|
| **Blazored.LocalStorage (v4.5.0)** | Manejo de tokens JWT y persistencia de sesión. |
| **FluentValidation (v12.0.0)** | Validaciones elegantes y centralizadas para formularios. |
| **MudBlazor (v8.8.0)** | Framework UI moderno basado en Material Design. |
| **System.IdentityModel.Tokens.Jwt (v8.12.1)** | Manejo de tokens JWT. |
| **Microsoft.AspNetCore.Components.Authorization** | Autenticación basada en Claims. |
| **Microsoft.AspNetCore.Components.WebAssembly** | Ejecución de Blazor en el navegador. |

---

## 🧠 Servicios Principales

| Servicio | Descripción |
|-----------|--------------|
| **AuthenticationProviderJWT** | Gestiona el estado de autenticación del usuario. Valida y refresca automáticamente los tokens JWT, actualiza el contexto de sesión (`AuthenticationStateProvider`) y configura los encabezados HTTP con el token activo. |
| **HttpAdapterClient** | Cliente HTTP genérico que centraliza las peticiones al backend. Maneja errores, deserialización y realiza el **refresh token** automáticamente cuando el JWT expira. |
| **LoginService** | Maneja registro, login y logout. |
| **ThemeService** | Controla el tema actual (claro/oscuro) y su persistencia. |
| **DialogConfirmService** | Administra cuadros de confirmación. |
| **ToastService** | Muestra notificaciones de éxito o error. |
| **TokenRefreshService** | Refresca el token JWT cuando expira. |

---

## 🔐 Autenticación

El proyecto incluye un **AuthenticationProviderJWT**, encargado de:
- Leer el token JWT desde LocalStorage.  
- Validar su vigencia.  
- Refrescarlo automáticamente mediante el `TokenRefresher`.  
- Exponer el estado de autenticación a través del contexto de Blazor (`AuthenticationStateProvider`).

---

## 🌗 Temas Dinámicos

El ThemeService integra MudBlazor para ofrecer un cambio de tema (modo claro/oscuro).
El estado del tema se guarda en LocalStorage, por lo que se mantiene al recargar o reiniciar la aplicación.

---

## ✅ Validaciones

Utiliza **FluentValidation** para validar formularios comunes:

| Validator | Uso |
|------------|------|
| `LoginValidator` | Campos de login. |
| `ChangePasswordValidator` | Validación de contraseñas actuales/nuevas. |
| `RegisterValidator` | Validación de registro de usuario. |
| `PropertyValidator` | Validaciones genéricas reutilizables. |

---

## 🚀 Ejecución del Proyecto

1. Clonar el repositorio:  
   ```bash
   git clone https://github.com/Lorainnenava/BlazorBaseApp.git
   cd BlazorBaseApp
	```

2. Ejecutar el proyecto
   ```bash
	dotnet run
	```
3. Accede a la aplicación en tu navegador:
   ```bash
	http://localhost:5110/
	```
## 🧩 Extensión y Escalabilidad

El proyecto está diseñado para ser fácilmente extensible.
Para agregar nuevos servicios:

1. Crea una interfaz en `/Services/Interfaces.`
2. Implementa su lógica en `/Services.`
3. Regístralo en `ServicesDependencyInjection.cs.`


> 💡 Esta arquitectura base está pensada para servir como punto de partida en futuros proyectos Blazor, 
permitiendo reutilizar los servicios, patrones y componentes con mínima configuración adicional.

## 👩‍💻 Autor

Creado con ❤️ por [Lorainne Navarro Carrillo](https://github.com/Lorainnenava)  
Desarrolladora Full Stack


