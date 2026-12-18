# Observability

## Trace verilerini Zipkin'e gönderme

1. Docker Desktop çalışırken proje kökünde `docker compose up -d` komutuyla OpenTelemetry Collector, Zipkin ve Jaeger'ı başlatın.
2. Visual Studio'da `Observability.ConsoleApp` projesini çalıştırın veya `dotnet run --project .\Observability.ConsoleApp` komutunu kullanın.
3. [Zipkin arayüzünü](http://localhost:9411) açın, servis olarak `observability.consoleapp` seçin ve trace'leri arayın. Trace'ler [Jaeger arayüzüne](http://localhost:16686) de gönderilir.

Uygulama trace'leri OTLP gRPC ile varsayılan olarak `http://localhost:14317` adresindeki Collector'a gönderir. Collector, `otel-collector-config.yml` yapılandırmasına göre trace'leri Zipkin'e ve OTLP üzerinden Jaeger'a aktarır. Jaeger'ın doğrudan OTLP gRPC portu `4317` olarak kalır.

Collector adresi `OTEL_EXPORTER_OTLP_ENDPOINT` veya trace'e özel `OTEL_EXPORTER_OTLP_TRACES_ENDPOINT` ortam değişkeni ile değiştirilebilir. Visual Studio'daki `Container (Dockerfile)` profili Docker Desktop üzerinde host servisine erişmek için `http://host.docker.internal:14317` kullanır. Uygulama başka bir konteyner ağında çalıştırılırsa OTLP endpoint'ini o ağdan erişilebilen bir adrese ayarlayın.

Uygulama tamamlanan span'ları konsol girdisini beklemeden dışa aktarmayı dener. Collector trace'leri kendi kuyruğundan asenkron aktarır. Trace görünmüyorsa `docker compose logs otel-collector` çıktısını, konteynerleri ve endpoint erişimini kontrol edin. Örnek işlem Google'a istek ve yerel dosya yazma işlemi de yaptığından bunların başarılı olması gerekir.

## Order API ve Application Insights

`Observability.Order.API`, Application Insights bağlantı bilgisi yoksa bir uyarı yazar ve Application Insights olmadan başlar. Mevcut OpenTelemetry konsol ve OTLP exporter'ları çalışmaya devam eder. Application Insights'a telemetri göndermek için Azure portalından alınan bağlantı dizesini uygulamayı başlatmadan önce `APPLICATIONINSIGHTS_CONNECTION_STRING` ortam değişkeninde tanımlayın. Alternatif olarak .NET yapılandırmasında `ApplicationInsights:ConnectionString` anahtarı kullanılabilir; ortam değişkeni önceliklidir. Gerçek bağlantı bilgisini kaynak koduna veya paylaşılan yapılandırma dosyalarına eklemeyin.

Örneğin yerel geliştirmede proje klasöründe `dotnet user-secrets set "ApplicationInsights:ConnectionString" "<bağlantı dizesi>"` kullanılabilir. User Secrets kullanmak için projeye bir `UserSecretsId` eklenmesi gerekir.

## Payment API

`dotnet run --project .\InstrumentationsExamples\Observability.Payment.API --launch-profile http` ile API'yi başlatın. `POST http://localhost:5293/api/PaymentProcess/create` adresine `{"balance": 100}` biçiminde JSON gönderin. Örnek eşik 100'dür: daha düşük bakiye 400, eşit veya daha yüksek bakiye 200 döndürür; her iki sonuç da `ResponseDto` biçimindedir.

API, Shared projesindeki OpenTelemetry uzantısını ve istek/yanıt gövdelerini trace'e ekleyen middleware'i kullanır. OTLP hedefi `OTEL_EXPORTER_OTLP_ENDPOINT` ortam değişkeniyle ayarlanabilir.
