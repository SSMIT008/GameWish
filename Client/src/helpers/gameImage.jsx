import axios from "axios";

const baseApiUrl = window.config.apiUrl;

export const getGameImageUrl = (game) => {
    if (!game?.hasImage) { return null; }
    return `${baseApiUrl}/games/${game.id}/image`;
};

export const uploadGameImage = async (gameId, imageFile) => {
    if (!imageFile) { return; }
    const formData = new FormData();
    formData.append("image", imageFile);
    await axios.post(`${baseApiUrl}/games/${gameId}/image`, formData);
};