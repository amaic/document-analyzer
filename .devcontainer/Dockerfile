FROM ubuntu:24.04

RUN apt-get update && apt-get upgrade -y
RUN apt-get install -y curl git wget apt-transport-https software-properties-common ca-certificates bash-completion sudo

RUN wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh \
    && chmod +x dotnet-install.sh \
    && ./dotnet-install.sh --channel LTS --install-dir /usr/share/dotnet \
    && ln -s /usr/share/dotnet/dotnet /usr/bin/dotnet

RUN apt-get install -y ghostscript

RUN curl -fsSL https://download.docker.com/linux/ubuntu/gpg |gpg --dearmor -o /usr/share/keyrings/docker-archive-keyring.gpg \
    && echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/docker-archive-keyring.gpg] https://download.docker.com/linux/ubuntu $(lsb_release -cs) stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null \
    && apt-get update \
    && apt-get install -y docker-ce-cli

RUN userdel -r -f ubuntu
RUN groupadd -g 118 docker
RUN groupadd -g 1000 vscode \
    && useradd -u 1000 -g 1000 -m -s /bin/bash -G sudo -G docker vscode \
    && echo 'vscode ALL=(ALL) NOPASSWD:ALL' > /etc/sudoers.d/vscode \
    && chmod 0440 /etc/sudoers.d/vscode

RUN cat <<"EOD" >> /home/vscode/.bashrc 
eval "$(dotnet completions script bash)"
EOD

USER vscode
