# Roteiro de desenvolvimento

## Fase 0 | Preparação
- [x] Definir jogo offline e single-player.
- [x] Definir Android como plataforma-alvo.
- [x] Criar documentação inicial.
- [ ] Preparar projeto Unity com URP.

## Fase 1 | Pilotagem e física
- [ ] Criar uma cena de teste pequena.
- [ ] Implementar controle touch.
- [ ] Implementar aceleração, frenagem, direção e ré.
- [ ] Calibrar câmbio, embreagem e RPM.
- [ ] Implementar suspensão dianteira e traseira.
- [ ] Implementar aderência, transferência de peso e estabilidade.
- [ ] Refinar equilíbrio e sistema de grau por motocicleta.
- [ ] Adicionar câmera em terceira pessoa.
- [ ] Testar desempenho em Android.

## Fase 2 | Cidade inicial e trânsito
- [ ] Criar um bairro compacto com ruas, avenidas, calçadas e pontos de referência.
- [ ] Implementar cruzamentos, semáforos e sinalização.
- [ ] Adicionar carros, ônibus e motos controlados por IA simples.
- [ ] Adicionar pedestres em áreas seguras e definidas.
- [ ] Implementar regras básicas de circulação e prevenção de colisões.
- [ ] Otimizar quantidade de veículos e pedestres ativos.

## Fase 3 | Economia, trabalhos e progressão
- [ ] Criar carteira e saldo persistente do jogador.
- [ ] Criar trabalhos e missões offline, como entregas e serviços.
- [ ] Pagar recompensas e registrar objetivos concluídos.
- [ ] Definir preços de motos, peças, manutenção e personalização.
- [ ] Implementar salvamento local confiável.

## Fase 4 | Garagem e oficina
- [ ] Criar garagem para visualizar, guardar e selecionar motos.
- [ ] Implementar compra e venda de motocicletas.
- [ ] Criar personalização visual: pintura, rodas, acessórios e escapamento.
- [ ] Criar oficina com reparos, manutenção e troca de peças.
- [ ] Implementar melhorias mecânicas com efeitos equilibrados na pilotagem.

## Fase 5 | Polícia e fiscalização
- [ ] Adicionar viaturas e patrulhas com rotas simples.
- [ ] Criar pontos de blitz que possam variar entre sessões.
- [ ] Implementar abordagem e verificação fictícia de documentação do veículo.
- [ ] Criar infrações e consequências de jogo, como multas e custos.
- [ ] Garantir que o sistema seja previsível, justo e não interrompa a exploração sem motivo.

## Fase 6 | Expansão e otimização
- [ ] Expandir a cidade por setores.
- [ ] Adicionar mais motos fictícias e peças.
- [ ] Refinar áudio individual de cada motocicleta com gravações próprias/licenciadas.
- [ ] Melhorar iluminação, clima e ambientação sem comprometer o Android.
- [ ] Otimizar memória, carregamento, bateria e desempenho.
- [ ] Testar salvamento e todos os sistemas em aparelho Android.

## Ordem de dependências
1. A pilotagem precisa estar estável antes de depender dela em missões.
2. A cidade compacta e o trânsito precisam funcionar antes da expansão do mapa.
3. Trabalhos e recompensas alimentam a economia.
4. A economia alimenta compras, garagem, oficina e personalização.
5. Polícia e blitz entram depois que trânsito, veículos e regras básicas estiverem funcionando.

## Regra de produção
Não avançar para uma cidade enorme antes de a pilotagem funcionar bem em uma área pequena. Cada fase deve gerar uma versão testável antes de aumentar o escopo. O jogo permanece offline e single-player; nenhum sistema essencial pode depender de servidor.
