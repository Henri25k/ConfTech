# ConfTech

Sistema inicial de pedidos B2B para uma distribuidora de ingredientes de panificação.

## Projetos

- `src/ConfTech.Api`: API REST compartilhada em ASP.NET Core.
- `src/ConfTech.Web`: painel web da distribuidora, com catálogo, clientes, vendedores e pedidos recebidos.
- `src/ConfTech.Mobile`: interface web responsiva de pedidos, servida para o navegador e para o emulador.
- `src/ConfTech.Mobile.Android`: app Android .NET MAUI que abre a interface de pedidos no emulador.

## Executar

Para abrir o app como no projeto VanderTech, abra a pasta `ConfTech` no VS Code. Pressione `Ctrl+Shift+P` e escolha `Tasks: Run Task`, depois execute `ConfTech: Abrir emulador Pixel 9`. Inicie também a tarefa `ConfTech: Site + API + App Android`, e por fim `ConfTech: Build e instalar app Android`. O aparelho virtual usa o AVD `VanderTech_Pixel9_API36` já instalado neste computador. A tarefa de instalação publica o app em Release e instala o APK sem implantação incremental.


Requer .NET 10 SDK. No PowerShell, execute `.\iniciar.ps1` nesta pasta. O painel abre em `http://localhost:5081`; app de pedidos em `http://localhost:5082`; API em `http://localhost:5080`.

## Fluxos incluídos

- Consulta de cliente pelo CNPJ; cadastro PJ se ainda não estiver na base.
- Cadastro rápido de vendedor externo.
- Catálogo de produtos servido pela API, com preço e unidade.
- Montagem e envio de pedido item a item.
- Recuperação do último pedido para repetir ou editar quantidades.
- Painel da empresa para incluir produtos e acompanhar pedidos, clientes e vendedores.

Os pedidos começam com a condição de pagamento “A combinar”. As anotações de referência também citam carteira e roteiro de visitas, contas a receber, títulos parcelados, inadimplência, corte de pedidos e horários de envio. Esses processos estão documentados como próximos módulos e não fazem parte deste primeiro fluxo de pedido.

## Persistência e evolução

A API persiste os dados em `src/ConfTech.Api/data/conftech.json` e cria produtos de demonstração na primeira execução. Este armazenamento local mantém o protótipo funcional sem serviços externos; para produção, substitua-o por SQL Server ou PostgreSQL, configure autenticação por usuário e CNPJ e defina regras da distribuidora para preço, disponibilidade, aprovação e condição de pagamento.




