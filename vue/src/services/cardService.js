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
        return axios.post('card', card)
    },

    modifyCard(card) {
        return axios.put('card', card)
    }
}
