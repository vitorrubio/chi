FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore Chi.sln
RUN dotnet publish src/Vlr.Assistant.Host/Vlr.Assistant.Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
ARG ALLOWED_PROJECT_ROOTS=/mnt/projects/chi
ENV ALLOWED_PROJECT_ROOTS=$ALLOWED_PROJECT_ROOTS
ENV HOME_DIRECTORY=/mnt/projects
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ASPNETCORE_URLS=http://+:8080

RUN apt-get update \
    && apt-get install -y --no-install-recommends ca-certificates git curl gnupg tree \
    && rm -rf /var/lib/apt/lists/*

RUN mkdir -p /etc/apt/keyrings \
    && curl -fsSL https://deb.nodesource.com/gpgkey/nodesource-repo.gpg.key | gpg --dearmor -o /etc/apt/keyrings/nodesource.gpg \
    && echo "deb [signed-by=/etc/apt/keyrings/nodesource.gpg] https://deb.nodesource.com/node_22.x nodistro main" > /etc/apt/sources.list.d/nodesource.list \
    && apt-get update \
    && apt-get install -y --no-install-recommends nodejs \
    && rm -rf /var/lib/apt/lists/*

RUN npm install -g @openai/codex @google/gemini-cli @anthropic-ai/claude-code || true

RUN printf '#!/usr/bin/env sh\necho "groq CLI is not bundled by default. Configure GROQ_CLI_PATH in .env."\nexit 1\n' > /usr/local/bin/groq \
    && chmod +x /usr/local/bin/groq \
    && printf '#!/usr/bin/env sh\necho "opencode CLI is not bundled by default. Configure OPENCODE_CLI_PATH in .env."\nexit 1\n' > /usr/local/bin/opencode \
    && chmod +x /usr/local/bin/opencode \
    && printf '#!/usr/bin/env sh\necho "manus CLI is not bundled by default. Configure MANUS_CLI_PATH in .env."\nexit 1\n' > /usr/local/bin/manus \
    && chmod +x /usr/local/bin/manus

RUN addgroup --system --gid 1001 chi \
    && adduser --system --uid 1001 --ingroup chi chi

WORKDIR /app
RUN mkdir -p /app/data /app/docs /app/logs /mnt/projects && chown -R chi:chi /app /mnt/projects
COPY --from=build /app/publish .

USER chi
ENTRYPOINT ["dotnet", "Vlr.Assistant.Host.dll"]
