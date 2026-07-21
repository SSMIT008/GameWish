import React from "react";
import { Link } from "react-router-dom";

const RowTableGame = (properties) => {
    return (
        <tr>
            <td className="col-id">
                <div className="table-cell-clamp">{properties.id}</div>
            </td>

            <td className="col-title">
                <div className="table-cell-clamp">{properties.title}</div>
            </td>

            <td className="col-description">
                <div className="table-cell-clamp">{properties.description}</div>
            </td>

            <td className="col-genre">
                <div className="table-cell-clamp">{properties.genre}</div>
            </td>

            <td className="col-platform">
                <div className="table-cell-clamp">{properties.platform}</div>
            </td>

            <td className="col-studio">
                <div className="table-cell-clamp">{properties.studio}</div>
            </td>

            <td className="col-publisher">
                <div className="table-cell-clamp">{properties.publisher}</div>
            </td>

            <td className="col-release-date">
                {properties.releaseDate}
            </td>

            <td className="col-price">
                ${Number(properties.price).toFixed(2)}
            </td>

            <td className="col-has-image">
                {properties.hasImage ? "True" : "False"}
            </td>

            <td className="col-actions">
                <Link to={`/games/${properties.id}`} className="btn btn-primary-custom btn-sm">Details</Link>
            </td>
        </tr>
    );
};

export default RowTableGame;