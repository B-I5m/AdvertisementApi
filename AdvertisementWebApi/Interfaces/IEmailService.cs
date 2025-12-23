using AdvertisementWebApi.DTOs;
using MimeKit.Text;

namespace AdvertisementWebApi.Interfaces;

public interface IEmailService
{
    void SendEmail(MessageDto model,TextFormat format);
}