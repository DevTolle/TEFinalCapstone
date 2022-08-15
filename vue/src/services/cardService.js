import axios from 'axios';

export default {
    getCard(id) {
        return axios.get(`card/${id}`);
    },

    getAllCardsByUserId(id){
        return axios.get(`user/${id}`);
    },

    getCardsByDeck(id) {
        return axios.get(`card/deck/${id}`);
    },

    addCardToDeck(card) {
        return axios.post('card', card);
    },

    modifyCard(card) {
        console.log(card.id);
        return axios.put(`card/${card.cardId}`, card);
    },
    
    deleteCard(id) {
       return axios.delete(`card/${id}`)
    }
}
