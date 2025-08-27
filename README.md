# 🚀 WebHook Demo - Plataforma base de Webhooks Robusta e Escalável



[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=.net)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-00D4FF?style=for-the-badge)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

## 📖 Sobre o Projeto

O **WebHook Demo** é uma solução base e robusta para implementar webhooks em aplicações .NET. Desenvolvido com Clean Architecture, este projeto demonstra as melhores práticas para criar, gerenciar e entregar webhooks de forma confiável e segura.

### ✨ Características Principais

- 🔐 **Segurança Robusta**: Assinatura HMAC-SHA256 para verificação de integridade
- 📦 **Padrão Outbox**: Garantia de entrega at-least-once com persistência
- 🔄 **Retry Inteligente**: Sistema de retry exponencial com jitter
- 🚀 **Arquitetura Limpa**: Separação clara de responsabilidades
- 📊 **Monitoramento**: Rastreamento completo do ciclo de vida dos webhooks
- 🎯 **Eventos Tipados**: Suporte a diferentes tipos de eventos
- ⚡ **Performance**: Worker background para entrega assíncrona

## 🏗️ Arquitetura

```
┌─────────────────────────────────────────────────────────────┐
│                    WebHook Demo                            │
├─────────────────────────────────────────────────────────────┤
│  🌐 API Layer (Controllers)                                │
│  ├── OrdersController                                      │
│  └── SubscriptionsController                               │
├─────────────────────────────────────────────────────────────┤
│  🧠 Application Layer (Services)                           │
│  ├── EventPublisherService                                 │
│  └── SubscriptionService                                   │
├─────────────────────────────────────────────────────────────┤
│  🏛️  Domain Layer (Entities & Interfaces)                  │
│  ├── Subscription                                          │
│  ├── OutboxMessage                                         │
│  └── OutboxStatus                                          │
├─────────────────────────────────────────────────────────────┤
│  🔧 Infrastructure Layer                                   │
│  ├── AppDbContext (EF Core)                                │
│  ├── Repositories                                          │
│  └── SigningService                                        │
├─────────────────────────────────────────────────────────────┤
│  ⚙️  Worker Layer                                          │
│  └── DeliveryWorker (Background Service)                   │
└─────────────────────────────────────────────────────────────┘
```

## 🚀 Funcionalidades

### 1. **Gestão de Subscrições**
- Criação de webhooks com URLs de callback
- Suporte a múltiplos tipos de eventos
- Geração automática de segredos únicos
- Ativação/desativação de subscrições

### 2. **Publicação de Eventos**
- Sistema de eventos baseado em domínio
- Integração com padrão Outbox para confiabilidade
- Suporte a payloads JSON customizados
- Roteamento automático para subscritores

### 3. **Entrega Confiável**
- Worker background para processamento assíncrono
- Sistema de retry com backoff exponencial
- Dead letter queue para falhas persistentes
- Timeout configurável para requisições

### 4. **Segurança**
- Assinatura HMAC-SHA256 para verificação
- Timestamp para prevenção de replay attacks
- Headers de segurança padronizados
- Verificação de skew temporal

## 🛠️ Tecnologias Utilizadas

- **.NET 9.0** - Framework principal
- **Entity Framework Core** - ORM para persistência
- **PostgreSQL** - Banco de dados principal
- **Clean Architecture** - Padrão arquitetural
- **Background Services** - Processamento assíncrono
- **Dependency Injection** - Inversão de controle

## 📋 Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL](https://www.postgresql.org/download/) 12+
- [Rider](https://www.jetbrains.com/rider/) ou [Visual Studio](https://visualstudio.microsoft.com/)

## 🚀 Instalação e Configuração

### 1. **Clone o Repositório**
```bash
git clone https://github.com/seu-usuario/webhook-demo.git
cd webhook-demo
```

### 2. **Configure o Banco de Dados**
```bash
# Adicione a string de conexão no appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=webhook_demo;Username=seu_usuario;Password=sua_senha"
}
```

### 3. **Restore das Dependências**
```bash
dotnet restore
```

### 4. **Execute as Migrações**
```bash
cd WebHookDemo.Api
dotnet ef database update
```

### 5. **Execute a Aplicação**
```bash
# Terminal 1 - API
cd WebHookDemo.Api
dotnet run

# Terminal 2 - Worker
cd WebHookDemo.Worker
dotnet run
```

## 📚 Como Usar

### 1. **Criar uma Subscrição**
```http
POST /api/v1/subscriptions
Content-Type: application/json

{
  "callbackUrl": "https://sua-app.com/webhook",
  "eventTypes": ["order.created", "order.updated"]
}
```

**Resposta:**
```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "callbackUrl": "https://sua-app.com/webhook",
  "eventTypes": ["order.created", "order.updated"],
  "secret": "abc123def456..."
}
```

### 2. **Publicar um Evento**
```http
POST /api/v1/orders
Content-Type: application/json

{
  "amount": 99.99,
  "currency": "BRL"
}
```

### 3. **Receber o Webhook**
Seu endpoint receberá uma requisição com:

```http
POST https://sua-app.com/webhook
Content-Type: application/json
X-Event-Id: event_123
X-Event-Type: order.created
X-Timestamp: 2024-01-15T10:30:00Z
X-Signature: v1=abc123...

{
  "orderId": "order_456",
  "amount": 99.99,
  "currency": "BRL"
}
```

### 4. **Verificar a Assinatura**
```csharp
var isValid = SigningService.Verify(
    secret: "seu_secret",
    timestamp: timestamp,
    body: requestBody,
    signature: signature,
    allowedSkew: TimeSpan.FromMinutes(5)
);
```

## 🔧 Configurações

### **Worker Settings**
```json
{
  "Worker": {
    "MaxAttempts": 5,
    "BatchSize": 20,
    "PollingInterval": "00:00:02",
    "RequestTimeout": "00:00:08",
    "AllowedSkew": "00:05:00"
  }
}
```

### **Database Settings**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=webhook_demo;Username=user;Password=pass"
  }
}
```

## 📊 Monitoramento e Observabilidade

### **Status dos Webhooks**
- `Pending` - Aguardando entrega
- `Retrying` - Tentativa de reenvio
- `Succeeded` - Entrega bem-sucedida
- `DeadLetter` - Falha permanente

### **Métricas Importantes**
- Taxa de entrega bem-sucedida
- Tempo médio de entrega
- Número de tentativas por webhook
- Webhooks em dead letter

## 🧪 Testes

### **Executar Testes Unitários**
```bash
dotnet test
```

### **Testar Endpoints**
```bash
# Usar o arquivo WebHookDemo.Api.http no Rider/VS Code
# Ou usar ferramentas como Postman/Insomnia
```

## 🚀 Deploy

### **Docker**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0
COPY . .
ENTRYPOINT ["dotnet", "WebHookDemo.Api.dll"]
```

### **Azure/AWS**
- Configure o banco PostgreSQL
- Deploy da API como App Service/ECS
- Deploy do Worker como Background Service/Lambda

## 🤝 Contribuição

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 🙏 Agradecimentos

- Clean Architecture por Uncle Bob
- Padrão Outbox para confiabilidade
- Comunidade .NET por ferramentas incríveis



<div align="center">
  <p>Feito com ❤️  e .net </p>
  <p>⭐ Se este projeto te ajudou, considere dar uma estrela!</p>
</div>
