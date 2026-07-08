using System;
using System.Collections.Generic;
using System.Text;

namespace vivestone.bff.Core.Dtos.Responses;

public class GetTitularBeneficiarioResponse
{
    public Titular Titular { get; set; } = new();
    public List<Beneficiario> Beneficiarios { get; set; } = new();
    public List<Beneficiario> BeneficiariosInativos { get; set; } = new();
    public List<BeneficiarioFalecido> BeneficiariosFalecidos { get; set; } = new();
}

public class Titular
{
    public string Cpf { get; set; } = string.Empty;
    public string? NomeCompleto { get; set; }
    public Empresa Empresa { get; set; } = new();
    public string? Matricula { get; set; }
    public int? NumRegistro { get; set; }
    public string? Email { get; set; }
    public Plano Plano { get; set; } = new();
    public Perfil Perfil { get; set; } = new();
    public Situacao Situacao { get; set; } = new();
    public EstadoCivil EstadoCivil { get; set; } = new();
}

public class Empresa
{
    public int CodEmpresa { get; set; }
    public string? NomeEmpresa { get; set; }
}

public class Plano
{
    public int? CodigoPlano { get; set; }
    public string? NomePlano { get; set; }
    public string? CodigoModalidade { get; set; }
}

public class Perfil
{
    public int? CodigoPerfil { get; set; }
    public string? DescricaoPerfil { get; set; }
}

public class Situacao
{
    public int? CodigoSituacao { get; set; }
    public string? DescricaoSituacao { get; set; }
}

public class EstadoCivil
{
    public int? Codigo { get; set; }
    public string? Descricao { get; set; }
}

public class Beneficiario
{
    public string? NomeCompleto { get; set; }
    public string? Cpf { get; set; }
    public int CodigoDependente { get; set; }
    public DateTime? DataNascimento { get; set; }
    public GrauParentesco GrauParentesco { get; set; } = new();
    public string? Sexo { get; set; }
    public EstadoCivil EstadoCivil { get; set; } = new();
    public List<Telefone> Telefones { get; set; } = new();
    public string? Email { get; set; }
    public Endereco? Endereco { get; set; }
    public decimal? PercentualBeneficio { get; set; }
    public bool Incapacidade { get; set; }
}

public class GrauParentesco
{
    public int? Codigo { get; set; }
    public string? Descricao { get; set; }
}

public class Telefone
{
    public string Tipo { get; set; } = string.Empty;
    public string? Ddd { get; set; }
    public string? Numero { get; set; }
    public string? NumeroFormatado { get; set; }
}

public class Endereco
{
    public string? Cep { get; set; }
    public string? Logradouro { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
}

public class BeneficiarioFalecido
{
    public long CodigoDependente { get; set; }
    public string? NomeCompleto { get; set; }
    public string? Cpf { get; set; }
}
