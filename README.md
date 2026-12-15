# Observability

## Trace verilerini Zipkin'e gönderme

1. Docker Desktop çalışırken proje kökünde `docker compose up -d` komutuyla OpenTelemetry Collector, Zipkin ve Jaeger'ı başlatın.
2. Visual Studio'da `Observability.ConsoleApp` projesini çalıştırın veya `dotnet run --project .\Observability.ConsoleApp` komutunu kullanın.
3. [Zipkin arayüzünü](http://localhost:9411) açın, servis olarak `observability.consoleapp` seçin ve trace'leri arayın. Trace'ler [Jaeger arayüzüne](http://localhost:16686) de gönderilir.

Uygulama trace'leri OTLP gRPC ile varsayılan olarak `http://localhost:14317` adresindeki Collector'a gönderir. Collector, `otel-collector-config.yml` yapılandırmasına göre trace'leri Zipkin'e ve OTLP üzerinden Jaeger'a aktarır. Jaeger'ın doğrudan OTLP gRPC portu `4317` olarak kalır.

Collector adresi `OTEL_EXPORTER_OTLP_ENDPOINT` veya trace'e özel `OTEL_EXPORTER_OTLP_TRACES_ENDPOINT` ortam değişkeni ile değiştirilebilir. Visual Studio'daki `Container (Dockerfile)` profili Docker Desktop üzerinde host servisine erişmek için `http://host.docker.internal:14317` kullanır. Uygulama başka bir konteyner ağında çalıştırılırsa OTLP endpoint'ini o ağdan erişilebilen bir adrese ayarlayın.

Uygulama tamamlanan span'ları konsol girdisini beklemeden dışa aktarmayı dener. Collector trace'leri kendi kuyruğundan asenkron aktarır. Trace görünmüyorsa `docker compose logs otel-collector` çıktısını, konteynerleri ve endpoint erişimini kontrol edin. Örnek işlem Google'a istek ve yerel dosya yazma işlemi de yaptığından bunların başarılı olması gerekir.
