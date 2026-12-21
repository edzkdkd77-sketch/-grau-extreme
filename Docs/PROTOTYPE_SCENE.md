# Cena de protótipo: bairro e moto provisória

O script `PrototypeWorldBuilder.cs` cria uma área urbana simples usando formas primitivas do Unity. É um cenário de teste, não o mapa final nem um modelo comercial de motocicleta.

## Como usar
1. Importe os scripts do repositório para um projeto Unity 3D com URP.
2. Crie um GameObject vazio chamado `PrototypeWorld`.
3. Adicione o componente `PrototypeWorldBuilder`.
4. Pressione Play. O script cria o chão, cruzamentos, calçadas, prédios simples, uma moto provisória e uma câmera de acompanhamento.
5. Para testar o movimento no Editor, conecte temporariamente os métodos públicos do controlador a uma interface de teste ou crie um componente de entrada para teclado.

## Limitações desta versão
- O cenário é gerado por primitivas e serve apenas para validar escala e circulação.
- A moto é um bloco visual provisório com um Rigidbody simplificado.
- O script `MotorcycleTouchUI.cs` cria botões touch automaticamente quando a moto provisória é criada, incluindo acelerar, frear, direção, grau, embreagem e troca de marchas.\n- A embreagem pode ser mantida pressionada junto com o acelerador; ao soltar, o controlador aplica um pulso arcade de força e torque.
- O controlador precisa de ajustes de física e testes de colisão antes de qualquer build Android.
- O cenário não possui arte final, tráfego, pedestres, áudio ou sistema de missões.

## Próxima validação
Confirmar que a moto aparece no cenário, a câmera acompanha o veículo e o Rigidbody não atravessa o chão. Depois, implementar entrada touch e revisar a física de rodas e equilíbrio.
