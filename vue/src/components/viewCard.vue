<template>
  <div>
      <h1>Card</h1>
      <button v-on:click="getCard">Click Me As Jason Says</button>

  </div>
</template>

<script>
import cardService from '../services/cardService.js';

export default {
    name: 'card',
    data() {
        return {
            card: {
                cardId: 1,
                deckId: 1,
                question: '',
                answer: '',
            }

        }
    },

    methods: {
        getCard(cardId){

            return cardService.getCard(cardId);
        }

    }

}
</script>

<style>

</style>