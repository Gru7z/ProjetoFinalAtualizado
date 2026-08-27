document.addEventListener("DOMContentLoaded", function () {

    // ---------- PREVIEW DA IMAGEM ----------
    const inputImagem = document.getElementById("inputImagem");
    const iconeImagem = document.getElementById("iconeImagem");
    const textoImagem = document.getElementById("textoImagem");

    inputImagem.addEventListener("change", function () {
        const arquivo = inputImagem.files[0];
        if (!arquivo) return;

        const leitor = new FileReader();
        leitor.onload = function (e) {
            const box = inputImagem.previousElementSibling;
            box.innerHTML = `<img src="${e.target.result}" class="preview-upload">`;
        };
        leitor.readAsDataURL(arquivo);
    });

    // ---------- MÁSCARA DE PREÇO ----------
    const precoProduto = document.getElementById("precoProduto");
    precoProduto.addEventListener("input", function () {
        let valor = precoProduto.value.replace(/\D/g, "");
        valor = (Number(valor) / 100).toFixed(2) + "";
        valor = valor.replace(".", ",");
        precoProduto.value = "R$ " + valor;
    });

    // ---------- ENVIO DO FORMULÁRIO PARA A API ----------
    const form = document.getElementById("formVenderProduto");
    const mensagemVender = document.getElementById("mensagemVender");

    form.addEventListener("submit", async function (event) {
        event.preventDefault();

        const categoriaSelecionada = document.querySelector("input[name=Categoria]:checked");

        if (!categoriaSelecionada) {
            mostrarMensagem("Selecione uma categoria antes de publicar.", "danger");
            return;
        }

        const precoNumerico = precoProduto.value
            .replace("R$", "")
            .replace(/\./g, "")
            .replace(",", ".")
            .trim();

        const dadosFormulario = new FormData();
        dadosFormulario.append("Titulo", document.getElementById("tituloProduto").value);
        dadosFormulario.append("Descricao", document.getElementById("descricaoProduto").value);
        dadosFormulario.append("Categoria", categoriaSelecionada.value);
        dadosFormulario.append("Preco", precoNumerico);

        if (inputImagem.files[0]) {
            dadosFormulario.append("Imagem", inputImagem.files[0]);
        }

        const botaoPublicar = form.querySelector(".btn-publicar");
        botaoPublicar.disabled = true;
        botaoPublicar.textContent = "Publicando...";

        try {
            const resposta = await fetch("/api/produtos", {
                method: "POST",
                body: dadosFormulario
            });

            if (resposta.ok) {
                mostrarMensagem("Produto publicado com sucesso!", "success");
                form.reset();
                setTimeout(() => window.location.href = "/Home/Index", 1200);
            } else if (resposta.status === 401) {
                mostrarMensagem("Você precisa estar logado para publicar um produto.", "danger");
            } else {
                const erro = await resposta.json();
                mostrarMensagem(erro.mensagem || "Não foi possível publicar o produto. Verifique os campos.", "danger");
            }
        } catch (erro) {
            mostrarMensagem("Erro de conexão ao publicar o produto.", "danger");
        } finally {
            botaoPublicar.disabled = false;
            botaoPublicar.textContent = "PUBLICAR";
        }
    });

    function mostrarMensagem(texto, tipo) {
        mensagemVender.innerHTML = `<div class="alert alert-${tipo}">${texto}</div>`;
    }

});
