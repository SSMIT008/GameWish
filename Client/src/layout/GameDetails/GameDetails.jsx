import React, { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import axios from "axios";
import Modal from "react-bootstrap/Modal";
import Footer from "../Footer/Footer";
import { getGameImageUrl, uploadGameImage } from "../../helpers/gameImage";

const baseApiUrl = process.env.REACT_APP_API_URL;

const GameDetails = () => {
    const [game, setGame] = useState(null);
    const [gameImage, setGameImage] = useState(null);
    const [imageVersion, setImageVersion] = useState(0);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");
    const [showDeleteModal, setShowDeleteModal] = useState(false);
    const [showUpdateModal, setShowUpdateModal] = useState(false);
    const { id } = useParams();
    const navigate = useNavigate();
    const maxReleaseDate = new Date();
    maxReleaseDate.setFullYear(maxReleaseDate.getFullYear() + 10);
    const maxReleaseDateValue = maxReleaseDate.toISOString().split("T")[0];
    const imageUrl = getGameImageUrl(game);

    useEffect(() => {
        const getGame = async () => {
            try {
                setIsLoading(true);
                setError("");
                const url = `${baseApiUrl}/games/${id}`;
                const response = await axios.get(url);
                setGame(response.data);
            } catch (err) {
                console.error("Unable to load game:", err);
                setError("Game not found.");
            } finally {
                setIsLoading(false);
            }
        };
        getGame();
    }, [id]);

    const handleChange = (event) => {
        const { name, value } = event.target;
        setError("");
        setSuccess("");
        setGame((currentGame) => ({ ...currentGame, [name]: value }));
    };

    const handleImageChange = (event) => {
        setError("");
        setSuccess("");
        setGameImage(event.target.files?.[0] ?? null);
    };

    const handleBack = () => {
        navigate("/");
    };

    const handleOpenDeleteModal = () => {
        setError("");
        setSuccess("");
        setShowDeleteModal(true);
    };

    const handleCloseDeleteModal = () => {
        setShowDeleteModal(false);
    };

    const handleOpenUpdateModal = () => {
        setError("");
        setSuccess("");
        if (!game) { return; }
        if (!game.title.trim() || !game.description.trim() || !game.genre || !game.platform || !game.studio.trim() || !game.publisher.trim() || !game.releaseDate || game.price === "") {
            setError("Please complete all required fields.");
            return;
        }
        setShowUpdateModal(true);
    };

    const handleCloseUpdateModal = () => {
        setShowUpdateModal(false);
    };

    const handleDelete = async () => {
        if (!game) { return; }
        try {
            setError("");
            const url = `${baseApiUrl}/games/${id}`;
            await axios.delete(url);
            setShowDeleteModal(false);
            navigate("/");
        } catch (err) {
            console.error("Unable to delete game:", err);
            setError("The game could not be deleted.");
            setShowDeleteModal(false);
        }
    };

    const handleUpdate = async () => {
        if (!game) { return; }
        const updatedGame = { description: game.description.trim(), genre: game.genre, platform: game.platform, studio: game.studio.trim(), publisher: game.publisher.trim(), releaseDate: game.releaseDate, price: Number(game.price) };
        try {
            setError("");
            setSuccess("");
            const url = `${baseApiUrl}/games/${id}`;
            await axios.patch(url, updatedGame);
            if (gameImage) {
                await uploadGameImage(id, gameImage);
                setGame((currentGame) => ({ ...currentGame, hasImage: true }));
                setGameImage(null);
                setImageVersion((currentVersion) => currentVersion + 1);
            }
            setShowUpdateModal(false);
            setSuccess("Game updated successfully!");
        } catch (err) {
            console.error("Unable to update game:", err);
            setError("The game could not be updated.");
            setShowUpdateModal(false);
        }
    };

    if (isLoading) {
        return (
            <div className="page-shell">
                <header className="page-title-container">
                    <h1 className="page-title">Game Details</h1>
                    <p className="page-subtitle">Loading game information...</p>
                </header>
                <main className="page-content form-page-content">
                    <section className="content-card form-card text-center">
                        <p className="mb-0">Loading game details...</p>
                    </section>
                </main>
                <Footer />
            </div>
        );
    }

    if (!game) {
        return (
            <div className="page-shell">
                <header className="page-title-container">
                    <h1 className="page-title">Game Details</h1>
                    <p className="page-subtitle">The requested game could not be found.</p>
                </header>
                <main className="page-content form-page-content">
                    <section className="content-card form-card">
                        <div className="alert alert-danger text-center">{error || "Game not found."}</div>
                        <div className="form-actions">
                            <button className="btn btn-secondary-custom" type="button" onClick={handleBack}>Back</button>
                        </div>
                    </section>
                </main>
                <Footer />
            </div>
        );
    }

    return (
        <div className="page-shell">
            <header className="page-title-container">
                <h1 className="page-title">Game Details</h1>
                <p className="page-subtitle">View and update the selected game</p>
            </header>
            <main className="page-content form-page-content">
                <section className="content-card form-card">
                    {imageUrl && (
                        <div className="game-details-image-container">
                            <img className="game-details-image" src={`${imageUrl}?v=${imageVersion}`} alt={`${game.title} cover`} />
                        </div>
                    )}

                    <div className="game-form">
                        <form onSubmit={(event) => event.preventDefault()}>
                            {error && (
                                <div className="alert alert-danger text-center">{error}</div>
                            )}

                            {success && (
                                <div className="alert alert-success text-center">{success}</div>
                            )}

                            <div className="mb-3">
                                <label className="form-label" htmlFor="title">Enter Game Title:</label>
                                <input id="title" className="form-control" type="text" name="title" value={game.title} disabled />
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="description">Enter Game Description:</label>
                                <textarea id="description" className="form-control" rows={3} name="description" value={game.description} maxLength={300} required onChange={handleChange} />
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="genre">Game Genre:</label>
                                <select id="genre" className="form-select" name="genre" value={game.genre} required onChange={handleChange}>
                                    <option value="">Select Genre</option>
                                    <option value="Action">Action</option>
                                    <option value="Adventure">Adventure</option>
                                    <option value="RPG">RPG</option>
                                    <option value="JRPG">JRPG</option>
                                    <option value="Strategy">Strategy</option>
                                    <option value="RTS">RTS</option>
                                    <option value="TurnBased">Turn-Based</option>
                                    <option value="Simulation">Simulation</option>
                                    <option value="Survival">Survival</option>
                                    <option value="Shooter">Shooter</option>
                                    <option value="Platformer">Platformer</option>
                                    <option value="Metroidvania">Metroidvania</option>
                                    <option value="Roguelike">Roguelike</option>
                                    <option value="Puzzle">Puzzle</option>
                                    <option value="Racing">Racing</option>
                                    <option value="Sports">Sports</option>
                                    <option value="Fighting">Fighting</option>
                                    <option value="Horror">Horror</option>
                                    <option value="Stealth">Stealth</option>
                                    <option value="OpenWorld">Open World</option>
                                    <option value="MMORPG">MMORPG</option>
                                    <option value="Indie">Indie</option>
                                </select>
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="platform">Game Platform:</label>
                                <select id="platform" className="form-select" name="platform" value={game.platform} required onChange={handleChange}>
                                    <option value="">Select Platform</option>
                                    <option value="PC">PC</option>
                                    <option value="PlayStation">PlayStation</option>
                                    <option value="Xbox">Xbox</option>
                                    <option value="NintendoSwitch">Nintendo Switch</option>
                                </select>
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="studio">Enter Game Studio:</label>
                                <input id="studio" className="form-control" type="text" name="studio" value={game.studio} maxLength={50} required onChange={handleChange} />
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="publisher">Enter Game Publisher:</label>
                                <input id="publisher" className="form-control" type="text" name="publisher" value={game.publisher} maxLength={50} required onChange={handleChange} />
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="releaseDate">Enter Game Release Date:</label>
                                <input id="releaseDate" className="form-control" type="date" name="releaseDate" value={game.releaseDate} min="1958-10-18" max={maxReleaseDateValue} required onChange={handleChange} />
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="price">Enter Game Price:</label>
                                <input id="price" className="form-control" type="number" name="price" step="0.01" min="0" max="999.99" value={game.price} required onChange={handleChange} />
                            </div>

                            <div className="mb-3">
                                <label className="form-label" htmlFor="gameImage">Select Game Image:</label>
                                <input id="gameImage" className="form-control" type="file" accept={"image/png,image/jpeg,image/webp"} onChange={handleImageChange} />
                                {gameImage && (<div className="form-text">Selected image:{" "} {gameImage.name}</div>)}
                            </div>

                            <div className="form-actions form-actions-three">
                                <button className="btn btn-secondary-custom" type="button" onClick={handleBack}>Back</button>
                                <button className="btn btn-danger-custom" type="button" onClick={handleOpenDeleteModal}>Delete</button>
                                <button className="btn btn-primary-custom" type="button" onClick={handleOpenUpdateModal}>Update</button>
                            </div>
                        </form>
                    </div>
                </section>
            </main>

            <Footer />

            <Modal show={showDeleteModal} onHide={handleCloseDeleteModal} centered >
                <Modal.Header closeButton>
                    <Modal.Title>Delete Game</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    <p className="mb-2">Are you sure you want to delete this game?</p>
                    <strong className="modal-game-title">{game.title}</strong>
                </Modal.Body>
                <Modal.Footer>
                    <button className="btn btn-secondary-custom" type="button" onClick={handleCloseDeleteModal}>Cancel</button>
                    <button className="btn btn-danger-custom" type="button" onClick={handleDelete}>Delete</button>
                </Modal.Footer>
            </Modal>

            <Modal show={showUpdateModal} onHide={handleCloseUpdateModal} centered>
                <Modal.Header closeButton>
                    <Modal.Title>Update Game</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    <p className="mb-2">Are you sure you want to update this game?</p>
                    <strong className="modal-game-title">{game.title}</strong>
                </Modal.Body>
                <Modal.Footer>
                    <button className="btn btn-secondary-custom" type="button" onClick={handleCloseUpdateModal}>Cancel</button>
                    <button className="btn btn-primary-custom" type="button" onClick={handleUpdate}>Update</button>
                </Modal.Footer>
            </Modal>
        </div>
    );
};

export default GameDetails;