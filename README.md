# Distância e Bhaskara – TDE 1 (Exercício Prático 01)

Aplicativo .NET MAUI (.NET 10) com as duas calculadoras pedidas no Exercício Prático 01. Os dois apps ficam no mesmo projeto (`Distance`), cada um em uma página.

**Aluno:** Erick Bieniek – Ciência da Computação – URI Erechim

## Aplicativo 1: Calculadora de Distância entre Dois Pontos

Página `MainPage`.

- **Entradas:** quatro campos para as coordenadas do Ponto A (X₁, Y₁) e do Ponto B (X₂, Y₂).
- **Ação:** botão **"Calcular Distância"**.
- **Saída:** a distância aparece na tela com 2 casas decimais.
- **Fórmula:** distância euclidiana, `d = √((x₂ − x₁)² + (y₂ − y₁)²)`.

## Aplicativo 2: Calculadora de Fórmula de Bhaskara

Página `BhaskaraPage`.

- **Entradas:** três campos para os coeficientes A, B e C da equação `ax² + bx + c = 0`.
- **Ação:** botão **"Calcular Raízes"**.
- **Saídas:** o valor de Delta (Δ) e as raízes.
- **Regras:**
  - Δ = b² − 4ac
  - Δ < 0: mostra "A equação não possui raízes reais".
  - Δ = 0: mostra uma única raiz.
  - Δ > 0: mostra as duas raízes (X1 e X2).

## Validações

- Campo vazio ou com texto que não é número não fecha o app: aparece a mensagem "Preencha todos os campos com valores numéricos válidos."
- Aceita número com ponto ou com vírgula.
- No Bhaskara, o coeficiente A não pode ser zero (senão a equação não é do 2º grau).

## Navegação

Cada página tem um botão para ir para a outra ("Ir para Bhaskara" e "Ir para Distância").

## Estrutura

```
Distance/
├── Distance.slnx
└── Distance/
    ├── MainPage.xaml / .cs       Calculadora de Distância
    ├── BhaskaraPage.xaml / .cs   Calculadora de Bhaskara
    └── AppShell.xaml             rotas das duas páginas
```

## Como executar

1. Abrir `Distance/Distance.slnx` no Visual Studio 2026 (workload .NET MAUI).
2. Selecionar **Windows Machine** ou um emulador Android.
3. Executar (F5).
