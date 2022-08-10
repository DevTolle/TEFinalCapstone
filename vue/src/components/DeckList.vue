<template>
  <div>
    <h1>Deck List:</h1>
    <deck-card v-for="deck of listOfDecks"
         v-bind:key="deck.deckId" :title="deck.deckName" />
  </div>
</template>

<script>
import DeckService from '../services/DeckService.js';
import DeckCard from '../components/DeckCard.vue';

export default {
    name: 'deckList',
    data(){
        return {
            listOfDecks: [],
        }
    },

    components: {
        DeckCard
    },
    
    created() {
        DeckService.getAllDecksByUserId()
            .then(response => {
                if(response.status == 200){
                    this.listOfDecks = response.data;
                }
            })
    }

}

</script>

<style>

</style>