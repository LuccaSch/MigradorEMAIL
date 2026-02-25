# Migrador de EMAILS

Herramienta para migrar correos electrónicos a diversos formatos

El proyecto MigradoresEML está diseñado con una arquitectura desacoplada basada en interfaces, lo que permite extender fácilmente los orígenes, lectores y destinos de correo. 
Ademas incluye La libreria MigradorEMLApp que es una interfaz frontend desarrollada para dar una interfaz visual 

## Descripción general

El proceso de migración se encarga de:

Obtener correos desde un origen configurable

Leer y parsear archivos Origen

Persistir los correos en un archivo Destino

Reportar el progreso del proceso

Registrar eventos relevantes durante la ejecución

La lógica principal se centraliza en MigrationEngine , que orquesta todos los componentes involucrados.

## Arquitectura BACKEND

El sistema se compone de los siguientes componentes principales:

El Objeto MailData es el  corazon del migrador, este sera el objeto abstracto que se movera a lo largo de todo el sistema, su objetivo es representar un mail generico de cualquier tipo.

#### Diagrama de clase MailData
```mermaid
classDiagram

namespace MigradorEml.Model.Data {

    class MailData {
        +string Source
        +string MessageId
        +List~string~ References
        +string From
        +List~string~ To
        +List~string~ Cc
        +List~string~ Bcc
        +string Subject
        +DateTime? SentDate
        +string BodyText
        +string BodyHtml
        +List~AttachmentData~ Attachments
        +List~MailData~ NestedMails
        +bool HasAttachments
    }

    class AttachmentData {
        +string FileName
        +string FilePath
        +string ContentType
        +bool IsInline
        +string ContentId
    }
}

MailData "1" --> "*" AttachmentData : contains
MailData "1" --> "*" MailData : nested
```


El MigrationService es el servicio principal que coordina todo el proceso de migración, recibe interfaces   

    -IMailSource _source
    -IMailReader _reader
    -IMailTarget _target
    -ILogger _logger
    -IProgressReporter _progress
    -ITempStorage _temp

y genera la migracion con la funcion Execute()

#### Diagrama de clases MigrationService
classDiagram

```mermaid
class MigrationService {
    -IMailSource _source
    -IMailReader _reader
    -IMailTarget _target
    -ILogger _logger
    -IProgressReporter _progress
    -ITempStorage _temp
    +MigrationService(...)
    +void Execute()
}
```
### Flujo de ejecución

El flujo general de la aplicación es el siguiente:

El programa inicia el proceso de migración.

Se inicializa el destino (PST / Outlook).

Se obtiene la lista de correos a migrar.

Se inicia el reporte de progreso.

Por cada correo:

Se lee el archivo .eml

Se convierte a un modelo interno

Se guarda en el destino final

Se reporta el progreso

Se finaliza el destino.

Se cierra el reporte de progreso.

Se registra la finalización del proceso.

Donde: 

IMailSource
Define el origen de los correos (rutas, identificadores, etc.).

IMailReader
Responsable de leer y convertir los archivos .eml a un modelo de datos interno.

IMailTarget
Define el destino final de los correos (PST / Outlook).

ILogger
Encargado del registro de eventos y errores.

IProgressReporter
Reporta el progreso del proceso de migración.

### Diagramas de flujo

```mermaid
flowchart TD

    A[Inicio Execute] --> B[Log: Iniciando migración]
    B --> C[Target.Initialize()]
    C --> D[Obtener lista de mails desde IMailSource]
    D --> E[Materializar lista en memoria]
    E --> F[Progress.Start(total)]

    F --> G{Hay mails para procesar?}

    G -->|Sí| H[Tomar siguiente source]
    H --> I[Reader.Read(source)]
    I --> J[Target.SaveMail(mail)]

    J --> K[Progress.Report(processed)]
    K --> G

    I -->|CleanupException| L[Logger.Warning]
    L --> K

    I -->|Exception| M[Logger.Error]
    M --> K

    G -->|No| N[Target.FinalizeTarget()]
    N --> O[Progress.Finish()]
    O --> P[Logger.Info: Migración finalizada]
    P --> Q[TempStorage.Cleanup()]
    Q --> R[Fin]
```
## Arquitectura FRONTEND
