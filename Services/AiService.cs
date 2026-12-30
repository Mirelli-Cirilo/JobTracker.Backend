
using JobTracker.Backend.DTOs.Ai;
using JobTracker.Backend.Interfaces;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System;

namespace JobTracker.Backend.Services
{
    public class AiService : IAiService
    {
        private readonly IJobApplicationRepository _jobApplicationRepository;
        private readonly IProfessionalProfileRepository _profileRepository;
        private readonly HttpClient _httpClient;

        public AiService(
            IJobApplicationRepository jobApplicationRepository,
            IProfessionalProfileRepository profileRepository,
            HttpClient httpClient)
        {
            _jobApplicationRepository = jobApplicationRepository;
            _profileRepository = profileRepository;
            _httpClient = httpClient;
        }

        public async Task<AiAnalysisResponseDto> AnalyzeCompatibilityAsync(
            int userId,
            int jobApplicationId)
        {
            var profile = await _profileRepository.GetByUserIdAsync(userId);

            if (profile == null)
            {
                throw new InvalidOperationException(
                    "Professional profile not found. Please create your profile first.");
            }

            var jobApplication = await _jobApplicationRepository.GetById(
                jobApplicationId,
                userId);

            if (jobApplication == null)
            {
                throw new KeyNotFoundException(
                    "Job application not found.");
            }

            var prompt = $"""
                Analise a compatibilidade entre o perfil profissional e a vaga.

                PERFIL PROFISSIONAL:
                Cargo desejado: {profile.DesiredRole}
                Habilidades: {profile.Skills}
                Experiência: {profile.Experience}
                Formação: {profile.Education}
                Informações adicionais: {profile.AdditionalInformation}

                DESCRIÇÃO DA VAGA:
                {jobApplication.PositionDescription}
                """;


            var completePrompt = prompt + """

    Você é um avaliador especializado em recrutamento e seleção
    para vagas de tecnologia.

    Sua tarefa é analisar a compatibilidade entre o perfil profissional
    do candidato e a descrição da vaga.

    REGRAS DE AVALIAÇÃO:

    1. Analise individualmente os requisitos da vaga antes de calcular
       a pontuação.

    2. Dê maior peso aos requisitos obrigatórios (80%) e menor peso
       aos requisitos desejáveis (20%).

    3. Considere equivalências semânticas quando existirem evidências
       concretas no perfil profissional.

    4. Não invente experiências, conhecimentos, certificações ou
       habilidades que não estejam presentes no perfil.

    5. Não considere uma habilidade ausente apenas porque ela não
       foi mencionada explicitamente.

    6. Diferencie requisitos obrigatórios de requisitos desejáveis.

    7. Não considere o uso de PostgreSQL como comprovação automática
       de experiência com consultas SQL.

    8. Diferencie:
       - Conhecimento explicitamente informado.
       - Conhecimento inferido por evidências do perfil.
       - Conhecimento não identificado.

    9. Não conte a mesma evidência como comprovação de conhecimentos
       diferentes sem justificativa.

    10. Avalie a experiência profissional considerando atividades,
        responsabilidades e tecnologias utilizadas.

    FORMATO DA RESPOSTA:

    Retorne exclusivamente um JSON válido, sem Markdown,
    sem blocos de código e sem explicações fora do JSON.

    Utilize exatamente esta estrutura:

    {
      "compatibilityScore": 0,
      "scoreJustification": "Explique de forma objetiva como a pontuação foi calculada.",
      "summary": "Apresente um resumo geral da compatibilidade do candidato com a vaga.",
      "matchingSkills": [
        "Habilidades e conhecimentos identificados no perfil."
      ],
      "missingSkills": [
        "Habilidades desejáveis ou conhecimentos não identificados."
      ],
      "missingRequirements": [
        "Requisitos obrigatórios não identificados no perfil."
      ],
      "recommendations": [
        "Sugestões práticas para melhorar a compatibilidade."
      ]
    }

    REGRAS FINAIS:

    - compatibilityScore deve ser um número inteiro entre 0 e 100.
    - scoreJustification deve explicar os critérios utilizados.
    - summary deve apresentar uma avaliação equilibrada.
    - matchingSkills deve conter somente habilidades sustentadas
      por evidências do perfil.
    - missingSkills deve apresentar conhecimentos desejáveis
      não identificados.
    - missingRequirements deve apresentar requisitos obrigatórios
      não identificados.
    - recommendations deve conter sugestões relevantes e realistas.
    - Utilize listas vazias quando não houver itens.
    - Não invente informações para preencher os campos.
    - Não adicione propriedades além das especificadas.
    """;


            var request = new
            {
                model = "gemini-helium",
                input = completePrompt,
                store = false
            };

            using var response = await SendRequestWithRetryAsync(request);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Gemini API error: {response.StatusCode} - {responseBody}");
            }

            using var jsonDocument = JsonDocument.Parse(responseBody);

            var generatedText = jsonDocument.RootElement
                .GetProperty("steps")
                .EnumerateArray()
                .Where(step =>
                    step.GetProperty("type").GetString() == "model_output")
                .SelectMany(step =>
                    step.GetProperty("content").EnumerateArray())
                .Where(content =>
                    content.GetProperty("type").GetString() == "text")
                .Select(content =>
                    content.GetProperty("text").GetString())
                .FirstOrDefault(text =>
                    !string.IsNullOrWhiteSpace(text));

            if (generatedText == null)
            {
                throw new InvalidOperationException(
                    "Gemini did not return a text response.");
            }

            var analysis = JsonSerializer.Deserialize<AiAnalysisResponseDto>(
                generatedText,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (analysis == null)
            {
                throw new InvalidOperationException(
                    "Could not convert Gemini response into analysis DTO.");
            }

            return analysis;
        }

        private async Task<HttpResponseMessage> SendRequestWithRetryAsync(
    object request)
        {
            int[] delays = { 2000, 4000 };

            for (int attempt = 0; ; attempt++)
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "v1beta/interactions", request);

                bool shouldRetry =
                    response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable ||
                    response.StatusCode == System.Net.HttpStatusCode.TooManyRequests;

                if (!shouldRetry || attempt >= delays.Length)
                {
                    return response;
                }

                var retryAfter = response.Headers.RetryAfter?.Delta;

                var delay = retryAfter
                    ?? TimeSpan.FromMilliseconds(delays[attempt]);

                response.Dispose();

                await Task.Delay(delay);
            }
        }

    }
}
