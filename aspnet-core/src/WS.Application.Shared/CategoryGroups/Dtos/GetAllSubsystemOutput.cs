using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using WS.Common;
using System.Collections.Generic;

namespace WS.Subsystems.Dtos
{
    public class GetAllSubsystemOutput
    {
        public List<SubsystemsConsts> ListSubsystem { get; set; }
    }
}