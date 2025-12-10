using Projeto_perguntas_no_C_;

// /// PARTE INTRODUTÓRIA ///
Respostas respostas = new Respostas();

Console.WriteLine("Olá aluno, aqui você tem um questionário para responder\nsobre qual perfil você tera aqui no Senai.\n");

//////////////////////// PARTE DAS PERGUNTAS ////////////////////

/// REALISTA ///

Console.WriteLine("Esse é o questionário sobre o perfil Realista.\n");

Console.WriteLine("1. Gosto de trabalhar com ferramentas, máquinas ou objetos.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaR1 = int.Parse(Console.ReadLine());

Console.WriteLine("2. Prefiro atividades práticas a discussões teóricas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta\n:");
int perguntaR2 = int.Parse(Console.ReadLine());

Console.WriteLine("3. Gosto de consertar, montar ou construir coisas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaR3 = int.Parse(Console.ReadLine());

Console.WriteLine("4. Prefiro ambientes organizados e tarefas manuais.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaR4 = int.Parse(Console.ReadLine());

/// INVESTIGATIVO ///

Console.WriteLine("Esse é o questionário sobre o perfil Investigativo\n.");

Console.WriteLine("1.Gosto de resolver problemas complexos.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaI1 = int.Parse(Console.ReadLine());

Console.WriteLine("2. Tenho interesse em ciência, pesquisa ou experimentos.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaI2 = int.Parse(Console.ReadLine());

Console.WriteLine("3. Gosto de analisar informações e entender como as coisas funcionam.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaI3 = int.Parse(Console.ReadLine());

Console.WriteLine("4. Prefiro atividades que envolvam reflexão e lógica.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaI4 = int.Parse(Console.ReadLine());

/// ARTÍSTICO ///

Console.WriteLine("Esse é o questionário sobre o perfil Artístico.\n.");

Console.WriteLine("1. Gosto de criar, desenhar, inventar ou expressar ideias.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaA1 = int.Parse(Console.ReadLine());

Console.WriteLine("2. Prefiro atividades com liberdade e sem regras rígidas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaA2 = int.Parse(Console.ReadLine());

Console.WriteLine("3. Gosto de música, artes visuais, escrita ou atuação.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaA3 = int.Parse(Console.ReadLine());

Console.WriteLine("4. Sou imaginativo(a) e busco formas diferentes de fazer as coisas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaA4 = int.Parse(Console.ReadLine());

/// SOCIAL ///

Console.WriteLine("Esse é o questionário sobre o perfil Social.\n.");

Console.WriteLine("1. Gosto de ajudar, orientar ou cuidar de pessoas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaS1 = int.Parse(Console.ReadLine());

Console.WriteLine("2. Tenho facilidade para ouvir e compreender os outros.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaS2 = int.Parse(Console.ReadLine());

Console.WriteLine("3. Prefiro atividades que envolvem ensinar ou apoiar alguém.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaS3 = int.Parse(Console.ReadLine());

Console.WriteLine("4. Gosto de trabalhar em equipe e apoiar o bem-estar coletivo.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaS4 = int.Parse(Console.ReadLine());

/// EMPREENDEDOR ///

Console.WriteLine("Esse é o questionário sobre o perfil Empreendedor.\n.");

Console.WriteLine("1. Gosto de liderar, convencer ou motivar pessoas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaE1 = int.Parse(Console.ReadLine());

Console.WriteLine("2. Tenho iniciativa e gosto de tomar decisões.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaE2 = int.Parse(Console.ReadLine());

Console.WriteLine("3. Prefiro desafios que envolvam resultados e metas.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaE3 = int.Parse(Console.ReadLine());

Console.WriteLine("4. Gosto de criar projetos e colocar ideias em prática.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaE4 = int.Parse(Console.ReadLine());

/// CONVENCIONAL ///

Console.WriteLine("Esse é o questionário sobre o perfil \n.");

Console.WriteLine("1. Gosto de organizar, planejar e manter tudo em ordem.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaC1 = int.Parse(Console.ReadLine());

Console.WriteLine("2. Prefiro atividades com regras claras e rotina.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaC2 = int.Parse(Console.ReadLine());

Console.WriteLine("3. Gosto de trabalhar com documentos, tabelas ou registros.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaC3 = int.Parse(Console.ReadLine());

Console.WriteLine("4. Sou detalhista e cuidadoso(a) com informações.\n");
respostas.Opcoes();
Console.WriteLine("\nEscreva sua resposta:\n");
int perguntaC4 = int.Parse(Console.ReadLine());

////////////////////// CALCULO /////////////////////////

double mediaR = (perguntaR1 + perguntaR2 + perguntaR3 + perguntaR4) / 4;
double mediaI = (perguntaI1 + perguntaI2 + perguntaI3 + perguntaI4) / 4;
double mediaA = (perguntaA1 + perguntaA2 + perguntaA3 + perguntaA4) / 4;
double mediaS = (perguntaS1 + perguntaS2 + perguntaS3 + perguntaS4) / 4;
double mediaE = (perguntaE1 + perguntaE2 + perguntaE3 + perguntaE4) / 4;
double mediaC = (perguntaC1 + perguntaC2 + perguntaC3 + perguntaC4) / 4;


double maiorMedia = mediaR;
if (mediaI > maiorMedia) maiorMedia = mediaI;
if (mediaA > maiorMedia) maiorMedia = mediaA;
if (mediaS > maiorMedia) maiorMedia = mediaS;
if (mediaE > maiorMedia) maiorMedia = mediaE;
if (mediaC > maiorMedia) maiorMedia = mediaC;

//////////////// MOSTRAR PERFIL /////////////////


Console.WriteLine("\nVocê tem perfil(is) :\n");

if (mediaR == maiorMedia)
    Console.WriteLine("Realista: Mecânica, Automação, Usinagem, Eletricidade, Plástico, Costura.");
if (mediaI == maiorMedia)
    Console.WriteLine("Investigativo: Tecnologia da Informação, Eletroeletrônica, Manutenção, Plástico.");
if (mediaA == maiorMedia)
    Console.WriteLine("Artístico: Design de Produto, Impressão 3D, Comunicação Visual, Costura.");
if (mediaS == maiorMedia)
    Console.WriteLine("Social: Segurança do Trabalho, Educação, Saúde Ocupacional.");
if (mediaE == maiorMedia)
    Console.WriteLine("Empreendedor: Gestão, Vendas Técnicas, Logística.");
if (mediaC == maiorMedia)
    Console.WriteLine("Convencional: Administração, Controle de Qualidade, Planejamento.");

if (mediaR == mediaI && mediaR == mediaA && mediaR == mediaS && mediaR == mediaE && mediaR == mediaC)
{
    Console.WriteLine("\nTodas as suas médias são iguais. Você tem múltiplos interesses igualmente fortes!");
}