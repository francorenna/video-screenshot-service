# Video Screenshot Service

Microservicio en .NET 8 para capturar screenshots de videos (por ejemplo, streams `.m3u8`) usando FFmpeg.

## Características

- Captura imágenes de streams `.m3u8` o archivos de video accesibles por URL.
- Permite especificar el segundo exacto para la captura.
- Soporta formatos de salida PNG y JPG.
- API REST sencilla y lista para integrar.

## Estructura del proyecto

```
video-screenshot-service/
└── src/
    ├── Controllers/
    │   └── ScreenshotController.cs
    ├── Models/
    │   └── ScreenshotRequest.cs
    ├── Program.cs
    ├── ScreenshotService.cs
    └── ...
```

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [FFmpeg](https://ffmpeg.org/download.html) instalado y accesible en el PATH

## Instalación y ejecución

1. Clona este repositorio:
   ```bash
   git clone https://github.com/yourusername/video-screenshot-service.git
   cd video-screenshot-service/src
   ```
2. Restaura dependencias:
   ```bash
   dotnet restore
   ```
3. (En Linux) Instala FFmpeg si no lo tienes:
   ```bash
   sudo apt update
   sudo apt install ffmpeg
   ```
4. Ejecuta el microservicio:
   ```bash
   dotnet run
   ```

## Uso

Haz una petición POST a `/Screenshot` con un JSON como este:

```json
{
  "url": "https://test-streams.mux.dev/x36xhzz/x36xhzz.m3u8",
  "time": 10,
  "format": "png"
}
```

- `url`: URL del video (soporta `.m3u8`, `.mp4`, etc.)
- `time`: Segundo exacto donde tomar el screenshot (puede ser decimal)
- `format`: `"png"` o `"jpg"`

### Ejemplo con curl

```bash
curl -X POST http://localhost:5000/Screenshot \
  -H "Content-Type: application/json" \
  -d '{"url":"https://test-streams.mux.dev/x36xhzz/x36xhzz.m3u8","time":10,"format":"png"}' --output resultado.png
```

## Notas

- El microservicio valida los parámetros y devuelve errores claros si FFmpeg falla o la URL es inválida.
- El archivo de imagen se devuelve directamente como respuesta HTTP.

## Contribuciones
¡Contribuciones bienvenidas! Abre un pull request o issue para mejoras o correcciones.

## Licencia
Este proyecto está licenciado bajo la Licencia MIT. Consulta el archivo LICENSE para más detalles.