# 💳 PaymentService — Parcelamento de contratos

Aplicação de console em **C# / .NET 8** que calcula as **parcelas mensais de um contrato** pago por um serviço de pagamento online, aplicando juros simples por mês e taxa de pagamento.

O foco do projeto é o uso de **interfaces** e **injeção de dependência**: a regra de negócio (`ContractService`) não depende de um serviço de pagamento específico, e sim do contrato `IOnlinePaymentService`. Trocar o PayPal por outro serviço é só criar uma nova classe que implemente a interface.

## ✨ Funcionalidades

- Cadastro do contrato: número, data e valor total
- Geração de N parcelas mensais com vencimento a partir da data do contrato
- Cada parcela recebe **juros simples de 1% ao mês** (multiplicado pelo número da parcela) e **taxa de pagamento de 2%**
- Tratamento de erros de entrada (formato de data, números inválidos etc.)

## 🚀 Como executar

Pré-requisito: [.NET SDK 8](https://dotnet.microsoft.com/download) ou superior.

```bash
git clone https://github.com/DanielBila/PayrollCalculator.git
cd PayrollCalculator
dotnet run --project PaymentService
```

### Exemplo

```
Enter contract data
Number: 8028
Date (dd/MM/yyyy): 25/06/2018
Contract value: 600.00
Enter number of installments: 3
25/07/2018 - $206.04
25/08/2018 - $208.08
25/09/2018 - $210.12
```

Cálculo da 1ª parcela: 600 / 3 = 200 → +1% de juros × 1 mês = 202 → +2% de taxa = **206,04**.

## 🏗️ Estrutura

```
PaymentService/
├── Entities/
│   ├── Contract.cs              # Contrato e sua lista de parcelas
│   └── Installment.cs           # Parcela (vencimento e valor)
├── Service/
│   ├── IOnlinePaymentService.cs # Interface do serviço de pagamento
│   ├── PaypalService.cs         # Implementação: taxa de 2% e juros de 1% a.m.
│   └── ContractService.cs       # Gera as parcelas usando a interface
└── Program.cs                   # Entrada de dados e exibição
```

## 🧠 Conceitos aplicados

- **Interfaces** e **inversão de dependência** (o serviço recebe a interface pelo construtor)
- Separação entre entidades e serviços
- Manipulação de datas (`DateTime.AddMonths`) e formatação de moeda com `CultureInfo`
- Tratamento de exceções específicas

## 🛠️ Tecnologias

- C#
- .NET 8
- Aplicação de console

## 👤 Autor

**Daniel Bila** — [GitHub](https://github.com/DanielBila)
