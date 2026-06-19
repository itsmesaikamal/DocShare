import api from "./api";

export const uploadDocument =
async (formData) =>
{
    const token =
        localStorage.getItem(
            "token");

    const response =
        await api.post(
            "/document/upload",
            formData,
            {
                headers:
                {
                    Authorization:
                    `Bearer ${token}`
                }
            });

    return response.data;
};